-- Test data. Run it right after schema.sql (or use npm run db:reset): running it twice duplicates every child and its events.
INSERT INTO child (name, birth_date, country)
VALUES
  ('Emma', '2018-03-05', 'Norge'),
  ('Lucas', '2016-12-20', 'Sverige'),
  ('Sofia', '2019-12-14', 'Finland');

INSERT INTO event (child_id, description, date, points)
SELECT c.id, e.description, e.date::date, e.points
FROM (
  VALUES
    ('Emma', 'Hjalp bestemor med å bære handleposer', '2026-02-14', 5),
    ('Emma', 'Ryddet rommet uten å bli spurt', '2026-06-03', 3),
    ('Emma', 'Gjemte brokkoli under bordet', '2026-10-21', -2),
    ('Lucas', 'Delte matpakken med en venn', '2026-01-09', 4),
    ('Lucas', 'Kranglet med søsteren sin', '2026-04-17', -4),
    ('Lucas', 'Gikk tur med hunden til naboen', '2026-08-25', 2),
    ('Lucas', 'Glemte å pusse tennene en hel uke', '2026-11-02', -2),
    ('Sofia', 'Malte på stueveggen', '2026-03-12', -6),
    ('Sofia', 'Sa unnskyld og hjalp til med å vaske', '2026-03-13', 2),
    ('Sofia', 'Spiste opp julekakene før jul', '2026-12-01', -3)
) AS e(child_name, description, date, points)
JOIN child c ON c.name = e.child_name;

INSERT INTO wish (child_id, title, description, priority, status)
SELECT c.id, w.title, w.description, w.priority, w.status
FROM (
  VALUES
    ('Emma', 'LEGO-togbane', 'Den med bro og tunnel', 1, 'approved'),
    ('Emma', 'Akebrett', NULL, 2, 'pending'),
    ('Emma', 'Mobiltelefon', 'For ung for egen telefon', 3, 'rejected'),
    ('Lucas', 'Fotballsko', 'Størrelse 34', 1, 'pending'),
    ('Lucas', 'Tegnesett', NULL, 2, 'pending'),
    ('Sofia', 'Dukkehus', 'Med møbler', 1, 'approved'),
    ('Sofia', 'Sparkesykkel', 'Rosa', 2, 'pending')
) AS w(child_name, title, description, priority, status)
JOIN child c ON c.name = w.child_name;
