# Signals API

This is a proposal for a "Signals" API that will allow an in-world bot to have specialised interaction with objects and avatars. It can be thought of as a simplified MCP protocol that is easy to implement in OpenSimulator and SecondLife. The intention is to allow in-world bots access to information that it would otherwise have trouble discerning efficiently.

## Revions

 * v0.1 - Exploratatory work
 * v0.2 - Reverses the initiator
 * v0.3 - Added `IAH` to discovery reply message to allow to distinguish between IAH and the schema response. The "chat://" URI reply now uses the instant messaage channel, and uses  the envelope format.
 * v0.4 - Added `x-secondlife-owner-key` requirement.
 * v0.5 - Defined object UUID transport identity and accepted IAH/SIG over object IM or targeted local chat.

## Basics

 * Our chosen public communication channel for discovery is -44448888.
 * This is currently only for safe unauthenticated queries and actions, i.e. stuff a normal player would be able to see with their own eyes, or hear, receive chat, or interact with public menus. A later API revision may account for trusted actions.
 * The initial API is a "discovery" protocol only that can return generic details to test the idea. We may later wish to refine this later with some fixed schemas for objects of certain types.
 * Initial cache max age for objects will be 5 minutes (300 seconds).
 * Protocol version remains 1 until first deployment.

## Discovery API

The bot will need to know about any objects that have this interaction ability. To achieve this, we use an "AYT" (sent by bot), followed by "IAH" (sent by object). This reply, contained within the response will be enough information for metaverse2mcp (and thus the bot) to communicate with it.

 * Whenever a bot enters a region, and then again at a fixed interval. The bot will then broadcast (equivalent of llRegionSay) an "AYT" message on the public channel "-44448888". This message a pipe '|' separated set of values. "<protocolVersion>|AYT". Broadcast should happen relatively infrequently at an interval slightly less than the max age of cached objects in metaverse2mcp, recommend `MAX_AGE - (MAX_AGE * 0.15) - (RND() * ( MAX_AGE * 0.15 ))`. 
 * The in-world object is constantly listening on the public channel for any sender for this "AYT" message. It should wait a short amount of time before sending the reply. Wait for a period of `10  + (RND() 10)`.  As soon wait is up, it sends an "IAH" (I am here) message directly to the sender of the AYT message as an instant message. This message is prefixed "_SIGNALS_:", followed by a  pipe '|' separated set of values. "_SIGNALS_:<protocolVersion>|IAH|<uri>". protocolVersion for the purposes of the prototype will be  "1".  uri will describe how metaverse2mcp will then further communicate with the object. See below for URI types.
  * An object MAY instead send the same prefixed `IAH` envelope directly to the bot with `llRegionSayTo` (or equivalent targeted local chat). The envelope formats and subsequent lookup behavior are identical for IM and local-chat transport.
  * metaverse2mcp listens for incoming object IM and local chat. On a `MessageFromObject` IM, the transport sender field (`FromAgentID`) can be the object's owner on OpenSim and MUST NOT be used as the cache identity. The object UUID is taken from the IM session/object ID (`IMSessionID` / message-block `ID`); on local chat it is taken from the object `SourceID`. When neither transport provides a non-zero object UUID, metaverse2mcp must ignore the discovery rather than keying it by the owner UUID.
  * metaverse2mcp recognizes `_SIGNALS_:<number>|IAH|...` as an IAH reply and does not forward it to the AI or emit it as a normal chat event. It caches the object by object UUID, never by owner or transport sender UUID. The cache entry contains object UUID, owner UUID when available, protocol version, URI, object metadata, position, region, and last-heard time. A repeated reply updates the entry for that same object. A background task removes entries not refreshed within the configured max cache age (300 seconds).
  * A new tool must be implemented in metaverse2mcp, "SignalsNearby" (`signals_nearby`), that takes an optional agent/owner UUID and an optional radius. It returns only signal-capable objects in the bot's current simulator and, when supplied, filters by owner UUID. Each result includes a stable `ObjectId`; distinct objects owned by the same avatar remain distinct results. Owner metadata is returned separately as `OwnerId`.
  * A second tool is required, "SignalsDescription" (`signals_description`). It takes the mandatory `objectId` returned by `signals_nearby` and retrieves that object's schema or protocol description. The object UUID, not its owner's UUID, is used to find the cache entry and correlate any asynchronous response.
  * The bot can then use existing MCP chat tools, or its own HTTP access to access the API as described by the schema.
  * Every change of region or reconnection clears the discovery cache.

### URIs

Three primary supported URI schemes.

 * `http://...../SIGNALS.json` if the object has an OpenAPI compatible schema it can generate, or `http://...../SIGNALS.md` for a text based protocol description for simpler objects. In this case, the object in question would (using LSL scripts) setup its own HTTP server that listens for requests for that URL and serves the schema or text description. This should be easy to implement, its just a normal HTTP request. The bot will send `x-secondlife-owner-key` with their user UUID as a hint (do not trust for security, can easily be spoofed externally). It should do this on HTTP requests.
 * `https://...../SIGNALS.json` if the object has an OpenAPI compatible schema it can generate, or `https://...../SIGNALS.md` for a text based protocol description for simpler objects. In this case, the object in question would (using LSL scripts) setup its own HTTP server that listens for requests for that URL and serves the schema or text description. This should be easy to implement, its just a normal HTTP request. The bot will send `x-secondlife-owner-key` with their user UUID as a hint (do not trust for security, can easily be spoofed externally). It should do this on HTTP requests.
 * `chat://<channel>/SIGNALS.json` if the object has an OpenAPI compatible schema it can generate, or `chat://<channel>/SIGNALS.md` for a text based protocol description for simpler objects. In this case, the object in question would (using LSL scripts) setup its own chat listener that listens for requests for messages are "SIGNALS.json" or "SIGNALS.md" and respond with the schema or text description. The client side (i.e. metaverse2mcp) would have to send the chat request, and wait itself for a short amount of time for the response (say 5 seconds maximum). A chat response will always start with the signal envelope and "SIG" mnemonic, i.e. "_SIGNALS_:<protocolVersion>|SIG|<schemaText>". Only accept responses whose object UUID equals the requested object's UUID, then take the first of those. For object IM responses the object UUID is read from the IM session/object ID; for local-chat responses it is read from `SourceID`. The owner/transport sender UUID is not used for this correlation.