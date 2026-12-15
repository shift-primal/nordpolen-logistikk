import { readFile } from "node:fs/promises";
import pg from "pg";

const file = process.argv[2];
if (!file) {
	console.error(
		"Usage: node --env-file-if-exists=.env scripts/run-sql.mjs <file.sql>",
	);
	process.exit(1);
}
if (!process.env.DATABASE_URL) {
	console.error(
		"DATABASE_URL is missing. Copy .env.example to .env and fill it in.",
	);
	process.exit(1);
}

const client = new pg.Client({ connectionString: process.env.DATABASE_URL });
await client.connect();
try {
	await client.query(await readFile(file, "utf8"));
	console.log(`Ran ${file}`);
} finally {
	await client.end();
}
