import csv
import json
import sqlite3
import os.path
import uuid


DATA_DIRECTORY = ""
dirname = os.path.abspath("../data")
encyclopedia_path = os.path.join(dirname, "fish_encyclopedia.csv")


# Static Fish Class 
class Fish():

    def add_fish_to_encyclopedia(content: dict):

        field_names = ["id", "name", "strength", "speed", "description"]
        
        with open(encyclopedia_path, 'a', newline='') as file:

            writer = csv.DictWriter(file, fieldnames=field_names)

            writer.writerow(content)

    # TODO: Implement
    def read_fish_list() -> str:
        print("test")
        
        with open(encyclopedia_path) as file:
            pass
        

    def read_fish_one() -> str:
        
        file_path = os.path.join(dirname, input("Type Fish Name: ") + ".json")

        with open(file_path, 'r') as file:

            print(file.read())

    # TODO: Implement
    def create_fish() -> str:
        
        fish_data = {
            "id": str(uuid.uuid4()), 
            "name": input("Input Fish Name: "),
            "strength": int(input("Input Fish Str: ")),
            "speed": int(input("Input Fish Speed: ")),
            "description": ""
        }

        Fish.add_fish_to_encyclopedia(fish_data)

        f_data = json.dumps(fish_data)

        with open(os.path.join(dirname, fish_data["name"] + ".json"), 'w') as file:
            file.write(f_data)

        return f_data

    # TODO: Implement
    def delete_fish() -> str:
        pass

    # TODO: Implement
    def update_fish() -> str:
        pass

    # TODO: Implement
    def initialize_fish_file():
        
        FILENAME = ""

        full_path = os.path.join(DATA_DIRECTORY, FILENAME)

        print(dirname)

# TODO: Implement
def parse_command(command: int):

    print("What would you like to do?")

    print('''
1. Read Fish Data
2. Create New Fish Data
3. Update Fish Data
4. Delete Fish Data
5. Initialize Fish File
6. Exit
          ''')

    command_dict = {
        10: Fish.read_fish_list,
        11: Fish.read_fish_one,
        2: Fish.create_fish,
        3: Fish.update_fish,
        4: Fish.delete_fish,
        5: Fish.initialize_fish_file,
        6: exit
    }

    return command_dict[command]