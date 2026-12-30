# Used to store static definitions for file pathing & headers for pandas dataframes.
from sqlalchemy import types
from sqlalchemy.sql.type_api import TypeEngine
NEW_FILE_NAME = "../data/new_npi.csv"
DEFAULT_DATA_PATH = "../data/npi_data.csv"


DEFAULT_HEADERS =  {
    "first_name": "XX", 
    "last_name": "XX", 
    "address_1": "XX",
    "address_2": "XX",
    "state": "XX", 
    "zip": "XXXXX",
    "phone": "XXXXXXXXXX",
    "taxonomy_code": "XXXXXXXXXX",
    "city": "XXXXX"
    }

DATA_CASTS = {
    "npi": types.CHAR(10),
    "first_name": types.VARCHAR(100),
    "last_name": types.VARCHAR(100),
    "credential": types.VARCHAR(50),
    "taxonomy_code": types.VARCHAR(10),
    "city": types.VARCHAR(100),
    "state": types.CHAR(2),
    "postal_code": types.VARCHAR(10),
    "phone": types.VARCHAR(20)
    }

NPPES_COLUMNS = {
    "NPI": "npi",
    "Entity Type Code": "entity_type",
    "Provider Last Name (Legal Name)": "last_name",
    "Provider First Name": "first_name",
    "Provider Credential Text": "credential",
    "Provider Business Practice Location Address City Name": "city",
    "Provider Business Practice Location Address State Name": "state",
    "Provider Business Practice Location Address Postal Code": "postal_code",
    "Provider Business Practice Location Address Telephone Number": "phone",
    **{f"Healthcare Provider Taxonomy Code_{n}": f"taxonomy_{n}" for n in range(1, 16)},
    **{f"Healthcare Provider Primary Taxonomy Switch_{n}": f"switch_{n}" for n in range(1, 16)},
    }

NEW_HEADERS = [
    "npi",
    "first_name",
    "last_name",
    "credential",
    "taxonomy_code",
    "city",
    "state",
    "postal_code",
    "phone"
    ]

STATE_FILTER = "CO"
