-- Test data for the child table. Run it right after schema.sql: running it twice inserts every child twice.
INSERT INTO child (name, birth_date, country)
VALUES
  ('Emma', '2018-03-05', 'Norge'),
  ('Lucas', '2016-12-20', 'Sverige'),
  ('Sofia', '2019-12-14', 'Finland');
