# Student Management

## Access database configuration

The application stores its Access database at one of these locations:

- **Visual Studio Debug builds:** `StudentManagement\Data\Students.accdb`, the existing project database.
- **Release/published builds:** `%LOCALAPPDATA%\StudentManagement\Data\Students.accdb`, which is writable for the current Windows user and does not require write access to the install directory.
- **Explicit override:** set `STUDENTMANAGEMENT_DATABASE_PATH` to the desired database path. An absolute path is recommended; relative values resolve from the application directory. This override takes precedence in Debug and Release builds.

The repository creates the parent directory and initializes a missing database, table, or required index without replacing an existing database or removing student records. Ensure the configured file is writable by the current user. If it is unavailable or inaccessible, startup reports a user-friendly error and writes technical details to `%LOCALAPPDATA%\StudentManagement\Logs\StudentManagement-errors.log` when possible.

For production, configure `STUDENTMANAGEMENT_DATABASE_PATH` through the deployment environment when the default per-user location is not suitable. Do not place a single Access database on a network share for simultaneous multi-user access; this application is designed around a local database file and does not provide multi-user concurrency management.
