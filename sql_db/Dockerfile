FROM mysql:8.0
# Copies schema to init folder for MySQL- runs when instance is spun up
COPY sql_db/npi_schema.sql     /docker-entrypoint-initdb.d/1_schema.sql
COPY sql_db/users_test.sql          /docker-entrypoint-initdb.d/2_users.sql
COPY sql_db/providers_test.sql /docker-entrypoint-initdb.d/3_load.sql
# The cleaned CSV from the pipeline
COPY npi-etl/data/new_npi.csv /var/lib/mysql-files/