CREATE TABLE IF NOT EXISTS customers(
    id INTEGER PRIMARY KEY, 
    name TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS recipients(
    id INTEGER PRIMARY KEY, 
    name TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS transfers(
    id TEXT PRIMARY KEY, 
    customer_id INTEGER REFERENCES customers(id), 
    recipient_id INTEGER REFERENCES recipients(id), 
    amount REAL,
    fee REAL,
    total REAL,
    status CHECK (status IN ("PENDING", "PAID", "FAILED", "CANCELLED")),
    created_at DEFAULT datetime('now'),
    name TEXT NOT NULL
);

INSERT INTO customers
                VALUES (1, 'Nyasha'),
                       (2, 'Rutendo'),
                       (3, 'Anesu');

INSERT INTO recipients
                VALUES (1, 'Jane'),
                       (2, 'John'),
                       (3, 'Jim');
                       (4, 'Sean');