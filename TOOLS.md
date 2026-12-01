# Tools

## Tool Surface

The server publishes tools including:

- `get_status`
- `diagnostic_thread_stack_dump`
- `diagnostic_thread_stack_dump_blocked`
- `signals_nearby`
- `signals_description`
- `bot_list`
- `bot_get`
- `bot_create`
- `bot_start`
- `bot_stop`
- `bot_restart`
- `bot_delete`
- `set_partner`
- `set_display_name`
- `avatar_profile_set_about_text`
- `sit`
- `sit_on_prim`
- `sit_on_prim_by_name`
- `sit_on_nearest_sittable_prim`
- `stand`
- `fly`
- `jump`
- `animation_start`
- `animation_stop`
- `animations_list`
- `active_animations`
- `chat`
- `chat_whisper`
- `chat_shout`
- `send_instant_message`
- `voice`
- `query_voice`
- `voices`
- `say`
- `move_by`
- `walk_to`
- `fly_to`
- `teleport_to`
- `teleport_to_landing_point`
- `teleport_to_url`
- `teleport_home`
- `teleport_to_region_handle`
- `teleport_to_landmark`
- `region_uuid`
- `map`
- `stop_movement`
- `start_movement`
- `look_at`
- `set_camera_heading`
- `get_camera_state`
- `follow`
- `monitor_agent`
- `agent_name_to_uuid`
- `stop_follow`
- `prim_create`
- `prim_set_position`
- `prim_set_scale`
- `prim_set_rotation`
- `prim_set_texture`
- `prim_set_face_params`
- `prim_nudge_face_uv`
- `prim_apply_uv_preset`
- `prim_tile_uv`
- `prim_tile_uv_non_uniform`
- `prim_set_name`
- `prim_set_description`
- `prim_link`
- `prim_unlink`
- `prim_inspect_linkset`
- `prim_set_linkset_root`
- `prim_reorder_linkset`
- `prim_bulk_adjust_links`
- `prim_set_next_owner_permissions`
- `prim_set_sale_info`
- `prim_set_group_ownership`
- `prim_clone`
- `prim_inspect`
- `prim_fetch_properties`
- `prim_set_build_params`
- `prim_set_flexible`
- `prim_set_light`
- `prim_set_sculpt`
- `prim_select`
- `prim_deselect`
- `prim_touch`
- `prim_touch_by_name`
- `prim_delete`
- `prim_delete_many`
- `prim_return_to_owner`
- `prim_take`
- `prim_rez_from_inventory`
- `prim_find_by_name`
- `prim_list_nearby`
- `prim_children`
- `avatars_nearby`
- `prim_query_objects`
- `prim_request_pay_price`
- `prim_buy`
- `wallet_get_balance`
- `pay`
- `inventory_list`
- `inventory_list_retrieve`
- `inventory_list_clear`
- `inventory_search`
- `landmark_list`
- `landmark_create`
- `inventory_give_item`
- `inventory_give_folder`
- `task_inventory_list`
- `task_inventory_take`
- `task_inventory_add`
- `task_inventory_remove`
- `inventory_read_text`
- `asset_upload_inventory`
- `asset_download`
- `texture_download`
- `mesh_inspect_gltf`
- `mesh_upload_gltf`
- `inventory_offer_policy_rule_add`
- `inventory_offer_policy_rules_list`
- `inventory_offer_policy_rules_clear`
- `inventory_offer_history_list`
- `event_stream_subscribe`
- `event_stream_unsubscribe`
- `event_stream_poll`
- `event_stream_history`
- `event_stream_stats`
- `inventory_offer_policy_rules_save`
- `inventory_offer_policy_rules_load`
- `object_monitor_sim_or_prim`
- `list_object_monitors`
- `close_object_monitor`
- `appearance_list_worn`
- `avatar_appearance_list_worn`
- `avatar_cache_list`
- `avatar_attachment_touch`
- `appearance_get_current_outfit`
- `appearance_wear_folder`
- `list_outfits`
- `appearance_wear_outfit`
- `appearance_attach_item`
- `appearance_detach_item`
- `appearance_rebake`
- `appearance_visual_params_list`
- `appearance_visual_param_set`
- `appearance_bake_diagnostics`
- `script_upload_agent`
- `script_upload_task`
- `script_copy_inventory_to_task`
- `script_get_task_running`
- `script_set_task_running`
- `env_get_region`
- `env_get_parcel`
- `env_reset_region`
- `env_reset_parcel`
- `env_set_region_raw`
- `env_set_parcel_raw`
- `env_get_legacy`
- `env_set_legacy_raw`
- `env_reset_legacy`
- `parcel_get_current`
- `parcel_get_by_local_id`
- `parcel_set_info`
- `parcel_set_landing`
- `parcel_access_list_get`
- `parcel_access_list_set`
- `parcel_flags_get`
- `parcel_set_flags`
- `parcel_eject_user`
- `parcel_join`
- `parcel_subdivide`
- `parcel_permission_diagnostics`
- `parcel_deed_to_group`
- `parcel_reclaim`
- `rlv_get_status`
- `rlv_set_runtime_enabled`
- `rlv_process_command`
- `rlv_list_restrictions`

Social/friends tools:
- `friend_list`
- `friend_offers_list`
- `friend_offer_send`
- `friend_offer_respond`
- `friend_remove`
- `friend_set_rights`
- `friend_rights_get`
- `friend_map_locate`
- `teleport_offer_send`
- `teleport_request_send`
- `teleport_offers_list`
- `teleport_requests_list`
- `teleport_offer_respond`
- `list_script_dialogs`
- `script_dialog_choice`
- `script_dialog_text_input`
- `list_script_animation_permission_requests`
- `script_animation_permission_respond`
- `group_invite_respond`

Social/friends notes:
- `friend_set_rights` controls the three viewer switches: see online, locate on map, and edit/delete/take objects.
- `friend_rights_get` reports both sides of rights (`myRights` and `theirRights`) for one friend UUID.
- Accepting a friendship offer from a configured handler auto-enables all three rights by default.
- `set_partner` updates local profile partnership data in the grid database (`userprofile.profilePartner`) for local users.
- `set_partner` with `partnerFirst` + `partnerLast` sets both sides in one call when both local users exist.
- `set_partner` with no partner parameters clears only the target user's partner; divorcing both users requires two calls.
- `set_display_name` requests a display-name update for the logged-in bot avatar via capability `SetDisplayName`; some grids require `oldDisplayName` to match current server state.
- `avatar_profile_set_about_text` updates the logged-in bot avatar's profile `AboutText` (use empty string to clear). It first reads current profile properties so the update preserves other profile fields.
- Incoming group invitations emit runtime event `groups.invite.received` on channel `friends`; use `groupId` (+ optional `sessionId`) with `group_invite_respond` to accept/decline.
- Incoming scripted object dialogs emit runtime event `script.dialog.received` on channel `general`; use `pendingDialogHandle` with `script_dialog_choice` (`buttonIndex=-1` cancels without responding).
- Scripted text-box prompts (for example `llTextBox`) can be answered with `script_dialog_text_input(pendingDialogHandle, text)` using the same pending dialog handle.
- Incoming object animation permission prompts emit runtime event `script.permission.animation.requested` on channel `general`; use `pendingPermissionHandle` with `script_animation_permission_respond`.

Signals notes:
- Discovery runs on channel `-44448888`; the bot broadcasts `1|AYT` when entering a region and then periodically.
- Object `IAH` replies are accepted as `_SIGNALS_:<version>|IAH|<uri>` envelopes over object IM or targeted local chat.
- Discovery cache entries are keyed by object UUID. For object IM, OpenSim exposes the object UUID in `IMSessionID` while `FromAgentID` is commonly the owner; local chat exposes the object UUID in `SourceID`.
- `signals_nearby` returns cached discoveries for the current simulator (and optional owner/radius filters), including `ObjectId`, `OwnerId`, protocol, URI, object, region, and position metadata. Multiple objects with the same owner remain separate entries.
- `signals_description(objectId)` uses the `ObjectId` returned by `signals_nearby` to select the cached object.
- `signals_description` for `chat://` URIs sends `SIGNALS.json`/`SIGNALS.md` request text on the target channel, then waits for `_SIGNALS_:<version>|SIG|<textContent>` from that same object UUID; an owner UUID is not used as the correlation key.
- While waiting for chat description replies, non-prefixed messages, non-`SIG` envelopes, and messages from other object UUIDs are ignored until timeout.

Chat notes:
- `chat` accepts optional `chatType` (case-insensitive) and defaults to `Normal`.
- Supported `chatType` values are `Whisper`, `Normal`, `Shout`, `StartTyping`, `StopTyping`, `Debug`, `OwnerSay`, `RegionSayTo`, `RegionSay`.
- `chat_whisper` and `chat_shout` are thin wrappers that set `chatType` to `Whisper`/`Shout` respectively.
- Receive-side local/group chat filtering is env-only via `LOCAL_CHAT_ALLOWED_TYPES` (comma/pipe/space-separated `ChatType` names, default `Normal`).
- Incoming local chat modalities not in `LOCAL_CHAT_ALLOWED_TYPES` are logged and ignored before AI routing.
- Incoming group chat (`SessionSend`) is filtered using the same allow-list and treated as `Normal` modality.
- In this stage, only avatar-to-bot IM is routed to Opencode.
- Optional handler mode: when `OPENSIM_HANDLER_CONFIG` points to a handler JSON file (default `/config/handlers.json`), only listed handler avatars may control the bot; others get a friendly deny reply.
- Prompt layering is enabled by default with this precedence (low -> high): built-in bridge prompt, project `AGENTS.md`, then in-world `AGENTS.md` notecard.
- In-world prompt install is strict and handler-gated by default: only notecards named `AGENTS.md` are eligible, and when `PROMPT_NOTECARD_REQUIRE_HANDLER=true`, only avatars listed in the handler JSON (or the configured parent controller) can install/replace it.
- IM supports "star commands" (prefixed with `*`) for live AI configuration per avatar conversation:
  - `*help` (summary of unique commands)
  - `*help <command>` (detailed variants for one command)
  - `*help all` (detailed variants for all commands)
  - `*status`
  - `*cancel` (abort the current in-flight AI request for this IM)
  - `*prompt status` (show prompt layer state)
  - `*prompt show [effective|builtin|project|notecard]` (preview prompt text)
  - `*prompt clear-notecard` (remove active in-world prompt layer)
  - `*prompt reload-project` (re-read project `AGENTS.md`)
  - `*permission list` (list pending policy permission requests)
  - `*permission allow <permission-id> [remember]` (approve a pending permission)
  - `*permission deny <permission-id> [remember]` (reject a pending permission)
  - `*question list` (list pending question prompts from Opencode tools)
  - `*question answer <question-id> <text>` (answer a pending question)
  - `*question reject <question-id>` (reject a pending question)
  - `*providers` (all available providers from Opencode)
  - `*providers configured` (only configured/active providers)
  - `*models [provider]` (live list from Opencode server)
  - `*auth methods [provider]` (list provider auth methods)
  - `*auth <provider-id> api <api-key>` (store provider API key over Opencode HTTP API)
  - `*auth <provider-id> oauth [method-index]` (start OAuth/device flow)
  - `*auth <provider-id> oauth-complete [method-index] [code]` (complete OAuth flow)
  - `*session list` (list all Opencode sessions)
  - `*session create [title] [--no-select]` (create a new Opencode session; selected for this IM by default)
  - `*session use <session-id>` / `*session select <session-id>` (switch this IM to an existing session)
  - `*session status` (show session status map for all sessions)
  - `*session current` (show the active session id mapped to this IM)
  - `*session details <session-id|current>` (show full session JSON)
  - `*session children <session-id|current>` (list child sessions)
  - `*session patch-title <session-id|current> <new-title>` (rename a session)
  - `*session summarize <session-id|current> [provider/model]` (request session summary)
  - `*session abort <session-id|current>` (abort a running session)
  - `*session delete <session-id|current> [--force]` (delete a session; confirmation required)
  - `*session delete --all [--force]` (delete all sessions; confirmation required)
  - `*projects` (list all Opencode projects)
  - `*project current` (show the current Opencode project)
  - `*configure <provider-name-or-id>` (select provider and auto-pick a model)
  - `*configure model <provider/model-id>`
  - `*configure thinking <low|medium|high|off>`
  - `*configure reset` / `*reset`
- Session switch behavior: `*session create` selects the created session for this IM by default; pass `--no-select` to keep the previous active session.
- Session switch validation: `*session use`/`*session select` validates the target session exists before switching.
- Busy-request behavior: if the bot is still processing a previous request, it will prompt you to use `*cancel`.
- Permission-request behavior: policy prompts can be answered with `yes`/`no` (mapped to latest pending request), or explicitly with `*permission allow|deny <permission-id> [remember]`.
- Question-request behavior: when Opencode emits question prompts (`question.asked`), the bot now auto-shows a friendly prompt in IM, and plain text replies are treated as answers when possible. You can still use `*question list`, `*question answer`, or `*question reject`.
- Event listener behavior: the bridge now keeps `/event` and `/global/event` listeners on to maintain pending permission/question state without extra runtime toggles.
- OAuth behavior: `*auth <provider> oauth-complete` now reports pending (instead of hard failing) when callback is accepted but provider activation has not propagated yet; complete browser approval and retry.
- Delete confirmation behavior: run `*session delete <id>` first to get a safety prompt, then rerun with `--force`.
- Bulk delete confirmation behavior: run `*session delete --all` first to get a safety prompt, then rerun with `--force`.
- Inventory offers from configured handler avatars are always accepted (policy rules are bypassed for handler offers).
- TODO: add local chat and group chat routing.
- Voice routing note: `VOICE_BACKEND=webrtc` is the supported backend for Piper WAV injection in this service.
- Security and upload hardening settings:
  - `OPENSIM_SECURITY_VERIFY_SERVER_CERTIFICATES` (default `true`) verifies TLS certificates during grid login/HTTP usage.
  - `OPENSIM_SECURITY_CA_BUNDLE_PATH` points to a PEM CA bundle used for TLS validation when custom/private CAs are required.
  - `OPENSIM_SECURITY_TRUST_CERTIFICATE` pins one trusted server certificate by SHA-256 fingerprint (hex, separators optional).
  - `OPENSIM_RESTRICT_TEXTURES_TO_MODEL_DIRECTORY` (default `true`) limits Collada texture path resolution to the model directory to reduce unsafe path usage.
- TODO: add a security policy to control which users the AI may respond to.

UV preset notes:
- `prim_touch` sends `client.Self.Touch(localId)` and supports optional `settleMs` (0..5000) for short post-touch waits.
- `prim_touch_by_name` resolves by object name from current simulator cache (nearest match wins when multiple prims match).
- `prim_apply_uv_preset` supports: `fit`, `reset`, `tile2x2`, `tile4x4`, `flipU`, `flipV`, `rotate90`, `rotate180`, `rotate270`, `center`.
- `prim_tile_uv` sets U/V repeat to the same numeric tiling factor (`NxN`).
- `prim_tile_uv_non_uniform` sets independent U/V repeat values.

Movement notes:
- `sit` performs a ground sit only (`SitOnGround`).
- `sit_on_prim` performs object sit handshake (`RequestSit` + wait for `AvatarSitResponse` + `Sit`) for a target local ID.
- `sit_on_prim_by_name` resolves nearest name match in current simulator cache, then performs the same object sit handshake.
- `sit_on_nearest_sittable_prim` picks the nearest candidate prim in radius (prefers explicit sit targets by default ordering) and performs object sit handshake.
- `walk_to`/`fly_to` use stepped autopilot waypoints for improved reliability over larger distances.
- `teleport_to` resolves named regions on the active simulator before teleporting, and also accepts Hypergrid `hop://` URLs or `host:port:RegionName` destinations.
- `teleport_to_url(url, x?, y?, z?)` parses and hops to `hop://`, `hops://`, `hg://`, `x-grid-location-info://`, `secondlife://`, `http(s)://` region SLURLs, and OpenSim `host:port:RegionName` Hypergrid addresses (including default-region URLs like `hop://grid.example.com:8002/`). Coordinates in `/x/y/z` or `(x,y,z)` are used unless overridden.
- `teleport_home()` teleports the bot back to its home location on its home grid (works from both local regions and foreign Hypergrid sims via OpenSim `HGEntityTransferModule.TeleportHome`).
- `teleport_offer_respond(requesterAgentId, sessionId, accept)` ensures the simulator EventQueue is running when `accept=true`, awaits actual teleport completion or failure (`TeleportFinish` / `TeleportFailed` / `AgentAlertMessage`), and returns diagnostic details if a lure is rejected or ignored.
- `region_uuid(globalX, globalY)` converts global map coordinates to a region handle using `PositionHelper.RegionHandleFromGlobal`, and returns region origin plus derived local coordinates.
- `map(regionHandle="0", itemType="AgentLocations", layerType="Objects")` queries map items via `Grid.MapItemsAsync`; when `regionHandle=0` the current simulator region is used.
- `map` returns per-item typed JSON payload rows (for example `MapAgentLocation`, `MapLandForSale`, `MapPGEvent`) including shared coordinates and each subclass-specific fields.
- `monitor_agent` starts a long-running BotTask that tracks one avatar UUID and emits `agentMonitor` events when observed status changes.
- `monitor_agent` only reports region/position/velocity/fly from current-region simulator cache; when the target is off-region those fields become unknown (`null`).
- Optional external presence fallback is disabled by default; set `AGENT_MONITOR_EXTERNAL_FALLBACK=true` to probe spawner/friend-map (throttled) only when the target is otherwise lost.

Agent lookup notes:
- `agent_name_to_uuid(first,last)` checks nearby simulator avatars (including Hypergrid visitor names rewritten as `First.Last @host:port`) and the friend list first, then falls back to `AvatarManager.RequestAvatarNameSearch` (`AvatarPickerReply`).
- `agent_find(first,last)` uses the same Hypergrid-aware name resolution before running a short-lived monitor snapshot.

Animation notes:
- `animation_start`/`animation_stop` accept either a built-in animation name (e.g. `DANCE1`, `WAVE`, `CLAP`, `SIT`) or a raw animation UUID.
- `animations_list` returns all built-in animation names/UUIDs from LibreMetaverse's `Animations` class.
- `active_animations(agentId?, resolveNames?)` returns the animations playing on the bot, or on another avatar when `agentId` is given, with their sequence IDs.
- Custom animations (furniture poses, AOs, HUDs) carry no name on the wire. For the bot's own animations each entry reports the object that started it (`sourceObjectId`, `sourceObjectName`, `sourceObjectLocalId`, `sourceIsAttachment`); the simulator does not send sources for other avatars.
- With `resolveNames` (default `true`) a custom animation gets its inventory name when the source object discloses the asset ids of its contents, which it does for objects the bot owns or can modify (its own attachments included). Otherwise the entry's `name` is the animation UUID.

Environment notes:
- `env_get_region`/`env_get_parcel` return a structured result with `PayloadJson` containing the LLSD object as JSON.
- `env_set_region_raw`/`env_set_parcel_raw` accept `payloadFormat` of `auto`, `json`, or `xml`.
- For EEP raw set, payload can be either a direct `EnvironmentData` map or a wrapper object containing `environment`.
- `env_set_legacy_raw` expects a legacy `EnvironmentSettings` LLSD map payload.

Land notes:
- `parcel_access_list_get(localId, listType)` returns `agents` filtered by `listType` (`both`, `access`, or `ban`).
- `parcel_access_list_set(localId, listType, action, agentIdsCsv)` supports `action`: `add`, `remove`, `replace`, `clear`.
- For `parcel_access_list_set`, `listType` must be `access` or `ban` (not `both`).
- `parcel_access_list_set(action="replace")` overwrites the target scope list with exactly the UUID set in `agentIdsCsv`.
- `parcel_access_list_set(action="clear")` clears the target scope list and ignores `agentIdsCsv`.
- `parcel_flags_get(localId?, forceRefresh?)` returns `flags` plus `flagsMask` and normalized `flagStates` booleans.
- `parcel_set_flags(localId, enableFlagsCsv?, disableFlagsCsv?)` applies `after = (before | enableFlags) & ~disableFlags`; overlapping flags are rejected.
- `parcel_deed_to_group(groupId, forceRefresh?)` resolves the current parcel under the bot and submits a deed request to the provided group UUID (bot must currently own the parcel).
- `parcel_reclaim()` resolves the current parcel under the bot and submits a reclaim request using `ParcelManager.Reclaim`.
- Example MCP call forms:
  - `parcel_access_list_set(localId=42, listType="access", action="add", agentIdsCsv="uuid-a,uuid-b")`
  - `parcel_access_list_set(localId=42, listType="ban", action="clear")`
  - `parcel_set_flags(localId=42, enableFlagsCsv="UseAccessList,AllowFly", disableFlagsCsv="UseBanList")`

RLV notes:
- RLV behavior is startup-gated by `ALLOW_RLV` (default `false`) and runtime-gated by `rlv_set_runtime_enabled`.
- Runtime RLV state is session-local and resets to disabled on restart.
- `rlv_process_command` is MCP-driven test/control input for command strings (IM-driven command intake remains disabled in this stage).
- `rlv_process_command` accepts commands with or without `@`; it normalizes before submission.
- `rlv_list_restrictions` lists active restrictions and supports optional filtering by behavior, sender UUID, and sender name contains match.

Inventory and asset notes:
- `asset_upload_inventory` accepts either a local file path or an `http/https` URL as `source`.
- `asset_upload_inventory` accepts `assetType`/`inventoryType` as explicit values or `auto` (inferred from source/name extension such as `.lsl`, `.txt`, `.jp2`, `.ogg`, `.bvh`).
- `asset_upload_inventory` with a texture type converts image files (PNG, JPEG, TGA...) to JPEG 2000 before uploading, resized to powers of two of at most 1024 with the alpha channel kept; a source that already is JPEG 2000 (`.jp2`, `.j2c`, or a codestream) is uploaded as it is. The new item gets full next-owner permissions. On Second Life a texture upload costs L$.
- `prim_inspect` reports a prim's floating text as `hoverText` and its colour as `hoverTextColor` (`r`, `g`, `b`, `a`, each 0..1; only when there is text).
- `asset_download` and `texture_download` use `outputMode`: `both` (default), `base64`, or `tempfile`.
- `mesh_inspect_gltf` preflights `.glb`/`.gltf` content and reports what can upload, what will be skipped, and texture ingest/transcode diagnostics.
- `mesh_upload_gltf` uploads mesh assets from local paths or HTTP sources and returns created inventory/asset IDs plus conversion warnings when present.
- For production workflows, run `mesh_inspect_gltf` in strict mode before `mesh_upload_gltf` to prevent partial uploads.
- Incoming inventory offers are policy-driven: first matching rule decides `accept` or `decline`; unmatched offers are declined by default.
- `asset_upload_inventory` with a notecard type creates the notecard item and then uploads its body through the notecard capability; plain text is wrapped in the Linden notecard container, a source that already starts with `Linden text version` is uploaded unchanged.
- `asset_download` with `assetType=Mesh` uses the mesh capability and returns the raw LLMesh asset; with `assetType=Material` it returns the glTF material asset (LLSD wrapping the material JSON).
- `inventory_search(nameContains, maxResults?, type?, folderIdOrPath?)` is an instant name search over the inventory the client has already cached; it reports how many folders had no cached contents so the caller knows when to run `inventory_list` on them first.
- `task_inventory_take` requests transfer from object (task) inventory into avatar inventory; server permissions determine copy-vs-move behavior.
- `task_inventory_add(objectLocalId, inventoryItemId, enableScript?, forceOverwrite?, allowMoveNoCopy?)` copies any agent inventory item (texture, animation, sound, notecard, script, object...) into an object's contents. Links are rejected. A no-copy item is refused unless `allowMoveNoCopy=true`, because adding it moves the only copy out of agent inventory.
- `task_inventory_remove(objectLocalId, taskItemId, objectId?)` deletes a contents item. The item is destroyed, not returned; use `task_inventory_take` first to keep it.
- `inventory_read_text(itemId, objectLocalId?, objectId?, maxChars?)` returns the text of a notecard or script, from agent inventory or in place from an object's contents (`itemId` is then the task item UUID). Notecards report their embedded item count; the result carries `length` and `truncated`.
- Cross-avatar "take/copy" is offer-based: you can receive what another avatar offers, but cannot arbitrarily pull from another avatar inventory.
- `inventory_offer_policy_rules_save`/`inventory_offer_policy_rules_load` persist policy rules as JSON; startup auto-load occurs when `INVENTORY_OFFER_POLICY_FILE` exists.
- `landmark_create` creates landmark assets/items in inventory using either current position or explicit local coordinates in the current region.
- `landmark_list` returns landmark names with both inventory item UUID and landmark asset UUID (useful for `teleport_to_landmark`).

Teleport notes:
- `teleport_to_landmark` accepts landmark inventory item UUID, landmark asset UUID, or landmark name.

Event stream notes:
- Hybrid default: use `event_stream_subscribe` once, then `event_stream_poll` with a cursor and non-zero `waitMs` for reactive long-poll behavior.
- Object update events are monitor-gated by default: call `object_monitor_sim_or_prim` to enable emission, inspect active monitors with `list_object_monitors`, and remove with `close_object_monitor`.
- Channels are split as `general`, `object`, `teleport`, `progress`, `follow`, `agentMonitor`, and `friends` (`all` is accepted as shorthand).
- Event filtering supports `eventTypes`, `radiusMeters`, `objectIds`, `objectLocalIds`, and `chatSources` on subscribe and poll.
- Buffers are bounded per channel; when full, oldest events are trimmed.
- `event_stream_poll` includes trim diagnostics (`CursorTrimmed`, `Trimmed*`) so clients can detect loss and recover.
- `event_stream_history` returns a short retained window (`lastSeconds`) for debugging/replay without changing subscription cursors.
- `event_stream_stats` reports current buffer occupancy and cumulative trim counters.

Appearance and script notes:
- `appearance_wear_folder` expects a folder containing wearable/attachment items (or links to them) and applies those items via `Appearance.WearOutfitAsync` without managing COF outfit-folder links.
- `list_outfits` returns folder names/UUIDs found under the My Outfits root (with fallback to a root folder named `My Outfits`/`Outfits`).
- `appearance_wear_outfit` resolves an outfit by name under My Outfits and updates only the COF outfit-folder link (it does not directly wear attachments/wearables).
- `appearance_attach_item` can use an explicit `attachmentPoint`, or falls back to the item's default point when available.
- `appearance_attach_item` and `appearance_detach_item` take `persist` (default `true`): the request goes through the Current Outfit Folder, so the attachment (or its removal) survives relogin. `persist=false` is a session-only attach/detach.
- `avatar_appearance_list_worn` reports another avatar's currently known attachment object UUIDs from simulator cache and includes local IDs when resolvable.
- `avatar_cache_list` is a diagnostics tool that dumps all currently cached `ObjectAvatars` entries across known simulators (including attachment snapshots per entry).
- `avatar_attachment_touch` is a convenience wrapper that resolves a target attachment (by `objectId` or `attachmentPoint`) and performs `client.Self.Touch(localId)` in one call.
- `avatar_attachment_touch` requires the target avatar/object to be known in the bot's current simulator cache; when multiple attachments match a point, pass `objectId` for strict targeting.
- `appearance_visual_params_list` exposes slider metadata (ranges/default/group/wearable) plus current values.
- `appearance_visual_param_set` edits one group-0 slider parameter and requests a rebake/update.
- `appearance_bake_diagnostics` returns baked texture slot IDs and optional cache-probe latency diagnostics.
- `script_upload_agent`/`script_upload_task` return compile status and compiler messages when the grid reports them.
- `script_set_task_running` can verify state by requesting `ScriptRunningReply` after sending the state change.

Inventory notes:
- `inventory_list_retrieve` returns `assetId` on item rows (folders return `null`), so you can pass that UUID directly to `asset_download`.

Scene and object notes:
- `prim_list_nearby(radiusMeters, maxResults, includeAttachments?, rootsOnly?, nameContains?, loadNames?)` lists prims nearest first. Rows carry `name`, `description`, `hoverText` (floating text) and `isAttachment`. Names and descriptions are not part of object updates, so with `loadNames` (default `true`) missing ones are requested from the simulator with properties-family requests (nothing is selected) and awaited for up to about 2.5 s.
- `prim_find_by_name` loads the names of the nearest unnamed root objects before searching.
- `prim_children(localId, recursive?, maxResults?)` lists the child prims of a linkset or HUD root, or the attachments of an avatar when given an avatar local ID.
- `avatars_nearby(radiusMeters?, maxResults?)` lists avatars with names, local IDs, positions, distances and sitting state. The bot is included (`isSelf`) and `selfLocalId` is returned.
- `prim_inspect(localId, includeFaceTextures)` reports `hoverText`, `hoverTextColor` (the floating text's `r`, `g`, `b`, `a`, each 0..1; only when there is text) and `isAttachment`. With `includeFaceTextures`, each face lists its texture entry (texture id, repeats, offsets, rotation, colour, alpha, glow, fullbright; `faceIndex -1` is the default entry) and, when the face has a PBR (glTF) material, a `pbr` object: `materialId`, `loaded`, `hasOverride`, `baseColorTextureId`, `baseColorR/G/B/A`, `alphaMode`, `alphaCutoff`, `doubleSided`, the base colour texture transform, emissive, normal and metallic-roughness texture ids and factors. On a PBR face the texture entry is normally blank; the `pbr` values are what a viewer draws.
- For a mesh prim, `sculpt.sculptTextureId` in `prim_inspect` is the mesh asset id, downloadable with `asset_download(assetType="Mesh")`; face index N is mesh submesh N.
- `prim_set_texture(localId, textureId, faceIndex)` takes the texture's asset id (the `assetId` of an inventory item, not its item id). `faceIndex=-1` sets every face.
- Texture edits (`prim_set_texture`, `prim_set_face_params`, the UV nudge/tile/preset tools) build on the bot's own last edit of that prim for five seconds, so quick consecutive edits do not overwrite each other while the simulator echo is still in flight.
- Scripted-object chat (`llSay`, `llOwnerSay`...) arrives on the event stream as `chat.local.received` with `isObject=True`, `objectId`, `objectName` and `ownerId`. It is never routed to the conversation handler.

Host notes:
- `POST /shutdown` (loopback only) logs the bot out and stops the host, for local supervisors that rebuild and relaunch.

## Common workflows

Use these as practical MCP call sequences when building assistants/agents on top of this server.

### 1) Wear an outfit folder and adjust attachments

1. Start an inventory listing for the outfit folder with `inventory_list`.
2. Retrieve the materialized results with `inventory_list_retrieve` to find the folder UUID.
3. Apply the outfit with `appearance_wear_folder(folderId, replaceItems=true)`.
4. Check current state with `appearance_list_worn` and optional outfit-link metadata with `appearance_get_current_outfit`.
5. Optionally attach/detach specific items with `appearance_attach_item` / `appearance_detach_item`.
6. If the grid needs it, request final update with `appearance_rebake(forceRebake=true)`.

Suggested tool flow:

```text
inventory_list(folderIdOrPath="", recursive=true)
inventory_list_retrieve(taskHandle="<inventory-list-task-handle>", maxResults=500, pageSize=500)
inventory_list_clear(taskHandle="<inventory-list-task-handle>")
appearance_wear_folder(folderId="<outfit-folder-uuid>", replaceItems=true)
appearance_list_worn(includeAttachmentsAndWearables=true, includeCurrentOutfit=true)
appearance_get_current_outfit()
appearance_attach_item(itemId="<attachment-item-uuid>", attachmentPoint="RightHand", replace=true)
appearance_detach_item(itemId="<attachment-item-uuid>")
appearance_rebake(forceRebake=true)
```

### 1b) Wear by saved outfit name

1. List available outfit folders with `list_outfits`.
2. Wear by exact folder name with `appearance_wear_outfit`.
3. Verify current state with `appearance_list_worn` and optional outfit-link metadata with `appearance_get_current_outfit`.

Suggested tool flow:

```text
list_outfits()
appearance_wear_outfit(outfitName="Evening Demo Look")
appearance_list_worn(includeAttachmentsAndWearables=true, includeCurrentOutfit=true)
appearance_get_current_outfit()
```

### 2) Upload script, push to object, and verify running state

1. Update an existing agent script item from local path/URL with `script_upload_agent`.
2. Copy that script into object task inventory with `script_copy_inventory_to_task`.
3. List task inventory (`task_inventory_list`) to confirm script item IDs on the object.
4. Start/stop and verify script state using `script_set_task_running(..., verifyAfterSet=true)`.
5. Query at any time with `script_get_task_running`.

Suggested tool flow:

```text
script_upload_agent(source="https://example.invalid/MyScript.lsl", itemId="<agent-script-item-uuid>", mono=true)
script_copy_inventory_to_task(objectLocalId=123456, inventoryScriptItemId="<agent-script-item-uuid>", enableScript=true)
task_inventory_list(objectLocalId=123456, objectId="<object-uuid>", maxResults=200)
script_set_task_running(objectId="<object-uuid>", scriptItemId="<task-script-item-uuid>", running=true, verifyAfterSet=true)
script_get_task_running(objectId="<object-uuid>", scriptItemId="<task-script-item-uuid>")
```

Alternative import example when you only have a source file/URL and want the server to infer type:

```text
asset_upload_inventory(source="./go-away.lsl", assetType="auto", inventoryType="auto", name="Go Away", description="Touch says Go away!", folderId="")
```

### 2b) Touch another avatar attachment and answer scripted text input

1. Discover known attachments on the target avatar with `avatar_appearance_list_worn`.
2. If attachment data is missing, run `avatar_cache_list` to verify whether the avatar is present in cache at all.
3. Touch one attachment directly with `avatar_attachment_touch` (prefer `objectId` for exact targeting).
4. If the attachment opens a dialog textbox, submit text with `script_dialog_text_input`.

Suggested tool flow:

```text
avatar_appearance_list_worn(avatarId="<target-avatar-uuid>")
avatar_cache_list()
avatar_attachment_touch(avatarId="<target-avatar-uuid>", objectId="<attachment-object-uuid>", settleMs=250)
list_script_dialogs(pendingDialogHandle="all")
script_dialog_text_input(pendingDialogHandle="<dialog-handle>", text="menu option text")
```

### 3) Manage inventory-offer policy rules with persistence

1. Optionally configure policy persistence file via env/CLI.
2. Add rules with `inventory_offer_policy_rule_add` (first match wins).
3. Inspect active rules and decisions with `inventory_offer_policy_rules_list` and `inventory_offer_history_list`.
4. Save/load explicitly with `inventory_offer_policy_rules_save` and `inventory_offer_policy_rules_load`.

Policy file configuration example:

```bash
export INVENTORY_OFFER_POLICY_FILE="./inventory-offer-policy.json"
export INVENTORY_OFFER_POLICY_AUTOSAVE="true"
```

Suggested tool flow:

```text
inventory_offer_policy_rule_add(name="accept-textures-from-builder", action="accept", senderAgentId="<avatar-uuid>", senderNameContains="", assetType="Texture", fromTask=null, destinationFolderId="<textures-folder-uuid>")
inventory_offer_policy_rule_add(name="decline-task-offers", action="decline", senderAgentId="", senderNameContains="", assetType="", fromTask=true, destinationFolderId="")
inventory_offer_policy_rules_list()
inventory_offer_history_list(maxResults=50)
inventory_offer_policy_rules_save(filePath="")
inventory_offer_policy_rules_load(filePath="", replaceExisting=true)
```

## Environment payload templates

Use these with `env_set_region_raw` or `env_set_parcel_raw` and `payloadFormat: "json"`.

Minimal direct `EnvironmentData` payload:

```json
{
  "day_length": 14400,
  "day_offset": 57600,
  "flags": 0,
  "day_cycle": {
    "type": "daycycle",
    "tracks": []
  }
}
```

Equivalent wrapper payload (`environment` key):

```json
{
  "environment": {
    "day_length": 14400,
    "day_offset": 0,
    "flags": 1,
    "day_cycle": {
      "name": "CrazyEEP",
      "type": "daycycle",
      "frames": {
        "914279448676717175": {
          "type": "water",
          "blur_multiplier": 0.12,
          "fresnel_offset": 0.2,
          "fresnel_scale": 0.9,
          "normal_scale": [
            6,
            6,
            6
          ],
          "normal_map": "822ded49-9a6c-f61c-cb89-6df54f42cdf4",
          "scale_above": 0.06,
          "scale_below": 0.35,
          "underwater_fog_mod": 0.1,
          "water_fog_color": [
            0,
            1,
            0.85
          ],
          "water_fog_density": 40,
          "wave1_direction": [
            1.8,
            -1.6
          ],
          "wave2_direction": [
            -1.7,
            -1.2
          ],
          "transparent_texture": "2bfd3884-7e27-69b9-ba3a-3e673f680004"
        },
        "15123771676403276959": {
          "type": "sky",
          "ambient": [
            1.8,
            0.2,
            1.4
          ],
          "cloud_color": [
            0.2,
            1.3,
            0.6
          ],
          "cloud_pos_density1": [
            1,
            0.9,
            1
          ],
          "cloud_pos_density2": [
            1,
            0.4,
            0.2
          ],
          "cloud_scroll_rate": [
            0.8,
            0.4
          ],
          "cloud_shadow": 0.05,
          "gamma": 1.4,
          "glow": [
            25,
            0.001,
            -0.52
          ],
          "legacy_haze": {
            "ambient": [
              1.5,
              0.4,
              1.3
            ],
            "blue_density": [
              0.08,
              0.35,
              0.95
            ],
            "blue_horizon": [
              1,
              0.15,
              0.02
            ],
            "density_multiplier": 0.0009,
            "distance_multiplier": 0.4,
            "haze_density": 0.2,
            "haze_horizon": 0.02
          },
          "moon_brightness": 0.1,
          "star_brightness": 80,
          "sunlight_color": [
            2.8,
            0.35,
            0.2,
            1
          ],
          "sun_scale": 2.5,
          "moon_scale": 0.6,
          "sun_arc_radians": 0.002,
          "sky_bottom_radius": 6360,
          "sky_top_radius": 6420,
          "planet_radius": 6360,
          "dome_offset": 0.96,
          "dome_radius": 15000,
          "max_y": 1605,
          "mie_config": [
            {
              "anisotropy": 0.95,
              "constant_term": 0,
              "exp_scale": -0.0007,
              "exp_term": 1,
              "linear_term": 0,
              "width": 0
            }
          ],
          "rayleigh_config": [
            {
              "constant_term": 0,
              "exp_scale": -0.00007,
              "exp_term": 1,
              "linear_term": 0,
              "width": 0
            }
          ],
          "absorption_config": [
            {
              "constant_term": 0.8,
              "exp_scale": 0,
              "exp_term": 0,
              "linear_term": 0,
              "width": 0
            },
            {
              "constant_term": 0.7,
              "exp_scale": 0,
              "exp_term": 0,
              "linear_term": -0.0001,
              "width": 0
            }
          ],
          "sun_rotation": [
            0,
            -0.8,
            0,
            0.6
          ],
          "moon_rotation": [
            0,
            0.8,
            0,
            0.6
          ],
          "halo_id": "12149143-f599-91a7-77ac-b52a3c0f59cd",
          "rainbow_id": "11b4c57c-56b3-04ed-1f82-2004363882e4",
          "bloom_id": "3c59f7fe-9dc8-47f9-8aaf-a9dd1fbc3bef",
          "cloud_id": "1dc1368f-e8fe-f02d-a08d-9d9f11c1af6b",
          "sun_id": "00000000-0000-0000-0000-000000000000",
          "moon_id": "d07f6eed-b96a-47cd-b51d-400ad4a1c428",
          "ice_level": 0,
          "moisture_level": 0,
          "droplet_radius": 800
        }
      },
      "tracks": [
        [
          {
            "key_keyframe": 0,
            "key_name": "914279448676717175"
          }
        ],
        [
          {
            "key_keyframe": 0,
            "key_name": "15123771676403276959"
          }
        ],
        [],
        [],
        []
      ]
    }
  }
}
```

Legacy payload starter for `env_set_legacy_raw`:

```json
{
  "type": "WL",
  "sky": {},
  "water": {}
}
```

Tip: call `env_get_region` or `env_get_legacy` first and use the returned `PayloadJson` as your edit baseline.

## Health endpoint

- `GET /healthz` returns runtime status plus bot location.