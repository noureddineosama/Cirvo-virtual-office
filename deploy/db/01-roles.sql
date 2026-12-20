-- Migrations run as cirvo_owner. The app connects as cirvo_app: not owner, not superuser, no BYPASSRLS (roadmap §4).
CREATE ROLE cirvo_app LOGIN PASSWORD 'cirvo_app_dev' NOSUPERUSER NOCREATEDB NOCREATEROLE NOBYPASSRLS;
GRANT CONNECT ON DATABASE cirvo TO cirvo_app;
GRANT USAGE ON SCHEMA public TO cirvo_app;
CREATE SCHEMA IF NOT EXISTS app AUTHORIZATION cirvo_owner;
CREATE SCHEMA IF NOT EXISTS platform AUTHORIZATION cirvo_owner;
GRANT USAGE ON SCHEMA app, platform TO cirvo_app;
ALTER DEFAULT PRIVILEGES FOR ROLE cirvo_owner IN SCHEMA app GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO cirvo_app;
ALTER DEFAULT PRIVILEGES FOR ROLE cirvo_owner IN SCHEMA platform GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO cirvo_app;

-- Infrastructure schemas owned by the application role: Wolverine (outbox/inbox) and Hangfire create and migrate their own
-- tables here at startup. They hold no row-level-secured business tables; the business schema "app" stays owner-only.
CREATE SCHEMA IF NOT EXISTS messaging AUTHORIZATION cirvo_app;
CREATE SCHEMA IF NOT EXISTS hangfire  AUTHORIZATION cirvo_app;
