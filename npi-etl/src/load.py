import pandas
from sqlalchemy import types
from .config import NEW_FILE_NAME, DATA_CASTS
import os

def load_npi_data(chunk:pandas.DataFrame, index=0, path_name=NEW_FILE_NAME, engine=None, table_name='providers') -> int:
    '''
    Responsible for loading transformed columns into SQL table & csv file. If SQLAlchemy
    engine is None, only the csv file is written to.
    '''
    # Added_lines will only change from 0 if engine exists + SQL Table is written to.
    added_lines = 0
    try:
        if chunk.empty:
            print(f"Chunk {index}: no rows- skipped.")
            return 0
        # Headers used for csv file.
        added_headers = not os.path.exists(path_name)
        if engine is None:
            print("Engine is None; CSV Only.")
        else:
            # Returns number of rows inserted into SQL table
            added_lines = chunk.to_sql(
                name=table_name, 
                con=engine, 
                # Casts columns to match MySQL table constraints, i.e. CHAR(2) 
                dtype=DATA_CASTS,
                if_exists='append',
                # method='multi' used to make inserts more efficient
                method="multi",
                chunksize=5_000,
                index=False
                )
            if added_lines is None:
                added_lines = len(chunk)
    # If the SQL table should be written to, but to_sql returned 0, ValueError is raised,
            if added_lines == 0:
                raise ValueError(f"ERROR: No rows were added to SQL DB.")
        # Write to csv; append header if first chunk, and append otherwise.
        chunk.to_csv(path_name, index=False, mode = 'a', header = added_headers)
    except Exception as error_msg:
        print(f"ERROR loading chunk {index}: {error_msg}")
        raise
    
    return added_lines