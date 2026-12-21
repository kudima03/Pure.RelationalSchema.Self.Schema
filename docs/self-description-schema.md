# Self-description schema

The schema named `"schemas"` that `RelationalSchemaSchema` exposes: 12 tables and 16 foreign keys. Every column is `NOT NULL`. Column types are the Pure column types `uuid`, `string`, `bool` and `int`. Entity tables carry a unique index on `uuid` (`UK`). The join tables that hold an ordered list of columns carry a `position` and a unique index on their owner and `position` (`UK`): `tables_to_columns` (`table_uuid`, `position`), `indexes_to_columns` (`index_uuid`, `position`) and `foreign_keys_to_columns` (`foreign_key_uuid`, `position`). The other join tables have no index.

```mermaid
erDiagram

    column_types {
        uuid uuid UK
        string name
    }

    columns {
        uuid uuid UK
        string name
        uuid column_type_uuid FK
    }

    indexes {
        uuid uuid UK
        bool is_unique
    }

    tables {
        uuid uuid UK
        string name
    }

    foreign_keys {
        uuid uuid UK
        uuid referencing_table_uuid FK
        uuid referenced_table_uuid FK
    }

    schemas {
        uuid uuid UK
        string name
    }

    tables_to_columns {
        uuid column_uuid FK
        uuid table_uuid FK, UK
        int position UK
    }

    tables_to_indexes {
        uuid index_uuid FK
        uuid table_uuid FK
    }

    indexes_to_columns {
        uuid index_uuid FK, UK
        uuid column_uuid FK
        int position UK
    }

    foreign_keys_to_columns {
        uuid foreign_key_uuid FK, UK
        int position UK
        uuid referencing_column_uuid FK
        uuid referenced_column_uuid FK
    }

    schemas_to_tables {
        uuid schema_uuid FK
        uuid table_uuid FK
    }

    schemas_to_foreign_keys {
        uuid schema_uuid FK
        uuid foreign_key_uuid FK
    }

    columns }o--|| column_types : "column_type_uuid → uuid"
    tables_to_columns }o--|| tables : "table_uuid → uuid"
    tables_to_columns }o--|| columns : "column_uuid → uuid"
    tables_to_indexes }o--|| indexes : "index_uuid → uuid"
    tables_to_indexes }o--|| tables : "table_uuid → uuid"
    indexes_to_columns }o--|| columns : "column_uuid → uuid"
    indexes_to_columns }o--|| indexes : "index_uuid → uuid"
    foreign_keys }o--|| tables : "referencing_table_uuid → uuid"
    foreign_keys }o--|| tables : "referenced_table_uuid → uuid"
    foreign_keys_to_columns }o--|| foreign_keys : "foreign_key_uuid → uuid"
    foreign_keys_to_columns }o--|| columns : "referencing_column_uuid → uuid"
    foreign_keys_to_columns }o--|| columns : "referenced_column_uuid → uuid"
    schemas_to_tables }o--|| tables : "table_uuid → uuid"
    schemas_to_tables }o--|| schemas : "schema_uuid → uuid"
    schemas_to_foreign_keys }o--|| foreign_keys : "foreign_key_uuid → uuid"
    schemas_to_foreign_keys }o--|| schemas : "schema_uuid → uuid"
```
