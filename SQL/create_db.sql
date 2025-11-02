CREATE TABLE table_students (
    id SERIAL PRIMARY KEY,
    last_name TEXT NOT NULL CHECK ( last_name != '' ),
    first_name TEXT NOT NULL CHECK ( first_name != '' ),
    faculty TEXT NOT NULL CHECK ( faculty != '' )
);

-- TEST DATA
INSERT INTO table_students (last_name, first_name, faculty)
VALUES ('Ivanov', 'Ivan', 'FIT'),
       ('Petrov', 'Petr', 'FIT'),
       ('Sidorov', 'Sidor', 'WD');