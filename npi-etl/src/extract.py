import pandas
# Found as return object type when returning read_csv with chunk limit.
from pandas.io.parsers.readers import TextFileReader
from .config import NEW_FILE_NAME, NPPES_COLUMNS
import os
from sqlalchemy import types

def return_npi_csv(file_path="npi_data.csv") -> TextFileReader:
    '''
    Returns csv contents, as an iterator of type 'TextFileReader'; loading the entire file 
    into memory would crash, as the base file is 11gb in size. 
    '''
    # Check if file already exists, deleting it if so; main.py should have renamed previous file if exists
    if os.path.exists(NEW_FILE_NAME):
        try:
            os.remove(NEW_FILE_NAME)
        # if failed, continue execution; transform.py and MySQL have validation catches.
        except Exception as error_msg:
            raise error_msg
    # Read csv into memory, in limited chunks
    data_iterator= pandas.read_csv(file_path, header = 0, chunksize = 500000, sep=',', usecols=list(NPPES_COLUMNS), dtype='string')

    # Return TextFileReader
    return data_iterator

if __name__ == '__main__':
    print(return_npi_csv("npi_data.csv"))