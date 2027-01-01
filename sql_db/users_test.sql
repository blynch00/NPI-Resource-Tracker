USE npi;

-- Test users for saving providers
INSERT INTO users (auth0_sub, email) VALUES
  ('test|user1', 'user1@example.com'),
  ('test|user2', 'user2@example.com'),
  ('test|user3', NULL);

-- Local app user with the same permissions as on the VM
CREATE USER 'app'@'%' IDENTIFIED BY 'Local-App-1';
GRANT SELECT, INSERT, UPDATE, DELETE ON npi.* TO 'app'@'%';

