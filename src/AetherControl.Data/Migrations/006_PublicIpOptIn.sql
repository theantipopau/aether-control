-- Public IP lookup is opt-in (Phase 82). Off by default: no outbound request until the user
-- turns it on in Settings. Existing installs keep the off state.
ALTER TABLE app_settings ADD COLUMN show_public_ip INTEGER NOT NULL DEFAULT 0;
