USE npi;
LOAD DATA INFILE '/var/lib/mysql-files/new_npi.csv'
INTO TABLE providers
FIELDS TERMINATED BY ',' OPTIONALLY ENCLOSED BY '"'
LINES TERMINATED BY '\n'
IGNORE 1 LINES
(@npi, @first, @last, @cred, @tax, @city, @state, @zip, @phone)
SET npi = @npi,
    first_name    = NULLIF(@first, ''),
    last_name     = @last,
    credential    = NULLIF(@cred, ''),
    taxonomy_code = NULLIF(@tax, ''),
    city          = NULLIF(@city, ''),
    state         = NULLIF(@state, ''),
    postal_code   = NULLIF(@zip, ''),
    phone         = NULLIF(@phone, '');


INSERT INTO saved (user_id, provider_npi)
SELECT (SELECT id FROM users WHERE auth0_sub = 'test|user1'), npi
FROM providers ORDER BY npi LIMIT 2;

INSERT INTO saved (user_id, provider_npi)
SELECT (SELECT id FROM users WHERE auth0_sub = 'test|user2'), npi
FROM providers ORDER BY npi DESC LIMIT 1;