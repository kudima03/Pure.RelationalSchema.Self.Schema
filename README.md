# Pure.RelationalSchema.Self.Schema

A concrete `ISchema` implementation that describes the relational schema metadata model itself — schemas, tables, columns, indexes, and foreign keys represented as a first-class database schema.

[![.NET build & test](https://github.com/kudima03/Pure.RelationalSchema.Self.Schema/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.RelationalSchema.Self.Schema/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.RelationalSchema.Self.Schema/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.RelationalSchema.Self.Schema/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.RelationalSchema.Self.Schema)](https://www.nuget.org/packages/Pure.RelationalSchema.Self.Schema)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

`Pure.RelationalSchema.Self.Schema` provides `RelationalSchemaSchema` — a sealed record that implements `ISchema` and models the database structure used to store relational schema metadata. The schema name is `"schemas"` and it contains 12 tables and 16 foreign keys representing the entities and relationships of a schema registry (schemas, tables, columns, column types, indexes, and foreign keys) along with all their join tables.

This package is the canonical self-description of the Pure relational schema storage model. It can be passed directly to a storage adapter (e.g. `Pure.RelationalSchema.Storage.PostgreSQL.Creation`) to create or migrate the metadata database.

## Public API

### `RelationalSchemaSchema`

```
namespace Pure.RelationalSchema.Self.Schema
public sealed record RelationalSchemaSchema : ISchema
```

| Member | Value |
|---|---|
| `Name` | `"schemas"` |
| `Tables` | 12 tables (see below) |
| `ForeignKeys` | 16 foreign keys (see below) |

### Tables

| Class | SQL name | Columns |
|---|---|---|
| `ColumnTypesTable` | `column_types` | `uuid`, `name` |
| `ColumnsTable` | `columns` | `uuid`, `name`, `column_type_uuid` |
| `IndexesTable` | `indexes` | `uuid`, `is_unique` |
| `TablesTable` | `tables` | `uuid`, `name` |
| `ForeignKeysTable` | `foreign_keys` | `uuid`, `referencing_table_uuid`, `referenced_table_uuid` |
| `SchemasTable` | `schemas` | `uuid`, `name` |
| `TablesToColumnsTable` | `tables_to_columns` | `column_uuid`, `table_uuid`, `position` |
| `TablesToIndexesTable` | `tables_to_indexes` | `index_uuid`, `table_uuid` |
| `IndexesToColumnsTable` | `indexes_to_columns` | `index_uuid`, `column_uuid`, `position` |
| `ForeignKeysToColumnsTable` | `foreign_keys_to_columns` | `foreign_key_uuid`, `position`, `referencing_column_uuid`, `referenced_column_uuid` |
| `SchemasToTablesTable` | `schemas_to_tables` | `schema_uuid`, `table_uuid` |
| `SchemasToForeignKeysTable` | `schemas_to_foreign_keys` | `schema_uuid`, `foreign_key_uuid` |

All entity tables (`column_types`, `columns`, `indexes`, `tables`, `foreign_keys`, `schemas`) carry a `uuid` unique index. The join tables that hold an ordered list of columns carry a unique index on their owner and `position`:

| Table | Unique index | Class |
|---|---|---|
| `tables_to_columns` | (`table_uuid`, `position`) | `TableUuidPositionUniqueIndex` |
| `indexes_to_columns` | (`index_uuid`, `position`) | `IndexUuidPositionUniqueIndex` |
| `foreign_keys_to_columns` | (`foreign_key_uuid`, `position`) | `ForeignKeyUuidPositionUniqueIndex` |

The other join tables have no index.

### Column order

The order of a table's columns, of an index's columns and of a foreign key's column pairs is stored in an `int` `position` column, so it does not depend on the order in which the storage returns rows:

- A `tables_to_columns` row places one column in its table.
- An `indexes_to_columns` row places one column in its index, so indexes on `(a, b)` and `(b, a)` stay different.
- A `foreign_keys_to_columns` row holds one referencing column, the referenced column it maps to and their position, so the i-th referencing column always pairs with the i-th referenced column.

Positions only need to be distinct within their table, index or foreign key; readers order by them, they do not count them.

### Foreign Keys

| Class | Referencing table → column | Referenced table → column |
|---|---|---|
| `ColumnsColumnTypesForeignKey` | `columns.column_type_uuid` | `column_types.uuid` |
| `TablesToColumnsTableForeignKey` | `tables_to_columns.table_uuid` | `tables.uuid` |
| `TablesToColumnsColumnForeignKey` | `tables_to_columns.column_uuid` | `columns.uuid` |
| `TablesToIndexesTableForeignKey` | `tables_to_indexes.table_uuid` | `tables.uuid` |
| `TablesToIndexesIndexesForeignKey` | `tables_to_indexes.index_uuid` | `indexes.uuid` |
| `IndexesToColumnsIndexForeignKey` | `indexes_to_columns.index_uuid` | `indexes.uuid` |
| `IndexesToColumnsColumnForeignKey` | `indexes_to_columns.column_uuid` | `columns.uuid` |
| `ForeignKeysReferencingTableForeignKey` | `foreign_keys.referencing_table_uuid` | `tables.uuid` |
| `ForeignKeysReferencedTableForeignKey` | `foreign_keys.referenced_table_uuid` | `tables.uuid` |
| `ForeignKeysToColumnsForeignKeyForeignKey` | `foreign_keys_to_columns.foreign_key_uuid` | `foreign_keys.uuid` |
| `ForeignKeysToColumnsReferencingColumnForeignKey` | `foreign_keys_to_columns.referencing_column_uuid` | `columns.uuid` |
| `ForeignKeysToColumnsReferencedColumnForeignKey` | `foreign_keys_to_columns.referenced_column_uuid` | `columns.uuid` |
| `SchemasToTablesSchemaForeignKey` | `schemas_to_tables.schema_uuid` | `schemas.uuid` |
| `SchemasToTablesTableForeignKey` | `schemas_to_tables.table_uuid` | `tables.uuid` |
| `SchemasToForeignKeysSchemaForeignKey` | `schemas_to_foreign_keys.schema_uuid` | `schemas.uuid` |
| `SchemasToForeignKeysForeignKeyForeignKey` | `schemas_to_foreign_keys.foreign_key_uuid` | `foreign_keys.uuid` |

## Dependencies

- [`Pure.RelationalSchema`](https://github.com/kudima03/Pure.RelationalSchema/tree/3.0.0) — concrete column type implementations (`StringColumnType`, `UuidColumnType`, etc.) and base record types used by all table, column, index, and foreign key implementations

## Target Frameworks

- .NET 7
- .NET 8
- .NET 9
- .NET 10
- .NET 11

## Installation

```
dotnet add package Pure.RelationalSchema.Self.Schema
```

## Usage

```csharp
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Self.Schema;
using Pure.RelationalSchema.Storage.PostgreSQL.Creation;

ISchema schema = new RelationalSchemaSchema();

// schema.Name.TextValue  == "schemas"
// schema.Tables.Count()  == 12
// schema.ForeignKeys.Count() == 16

// Pass to a storage adapter to create/migrate the metadata database
PostgreSqlCreatedSchema created = new PostgreSqlCreatedSchema(schema, connection);
```
