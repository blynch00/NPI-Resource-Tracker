-- NPI Project schema (MySQL 8.0)
-- Providers: reference data, written only by the Python pipeline.
-- Users, Saved: written only by BackendApi.
-- All DATETIME values are stored in UTC.

CREATE DATABASE IF NOT EXISTS npi
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

USE npi;

CREATE TABLE providers (
  npi            CHAR(10)      NOT NULL,                 -- always 10 digits, unique per provider
  first_name     VARCHAR(100)  NULL,
  last_name      VARCHAR(100)  NOT NULL,                 -- search depends on it
  credential     VARCHAR(50)   NULL,                     -- MD, NP, LCSW, ...
  taxonomy_code  VARCHAR(10)   NULL,                     -- primary taxonomy, e.g. 207Q00000X
  specialty      VARCHAR(255)  NULL,                     -- description of taxonomy_code
  city           VARCHAR(100)  NULL,
  state          CHAR(2)       NULL,
  postal_code    VARCHAR(10)   NULL,
  phone          VARCHAR(20)   NULL,
  updated_at     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP
                               ON UPDATE CURRENT_TIMESTAMP,

  PRIMARY KEY (npi),

  CONSTRAINT chk_providers_npi CHECK (npi REGEXP '^[0-9]{10}$'),

  -- Search: "last name starts with ..." optionally filtered by state.
  -- NPI lookups use the primary key; state-only searches aren't allowed.
  INDEX ix_providers_last_name_state (last_name, state)
) ENGINE = InnoDB;

-- ---------------------------------------------------------------------------
-- Users
-- ---------------------------------------------------------------------------
CREATE TABLE users (
  id             INT           NOT NULL AUTO_INCREMENT,
  auth0_sub      VARCHAR(128)  NOT NULL,
  email          VARCHAR(255)  NULL,
  created_at     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),
  UNIQUE INDEX ux_users_auth0_sub (auth0_sub)
) ENGINE = InnoDB;


-- ---------------------------------------------------------------------------
-- Saved (join table: a user saves many providers; a provider is saved by many users)
-- ---------------------------------------------------------------------------
CREATE TABLE saved (
  id            INT       NOT NULL AUTO_INCREMENT,       -- used in DELETE /saved/{id}
  user_id       INT       NOT NULL,
  provider_npi  CHAR(10)  NOT NULL,
  saved_at      DATETIME  NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (id),

  -- Blocks duplicate saves (409) and serves GET /saved (user_id is the first column).
  UNIQUE INDEX ux_saved_user_provider (user_id, provider_npi),
  -- Supports the foreign key to providers.
  INDEX ix_saved_provider_npi (provider_npi),

  CONSTRAINT fk_saved_users
    FOREIGN KEY (user_id) REFERENCES users (id)
    ON DELETE CASCADE,                                    -- deleting a user removes their saves
  CONSTRAINT fk_saved_providers
    FOREIGN KEY (provider_npi) REFERENCES providers (npi)
    ON DELETE RESTRICT                                    -- a saved provider can't be deleted; the pipeline upserts
) ENGINE = InnoDB;
