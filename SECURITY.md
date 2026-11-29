# Security

Report suspected vulnerabilities privately to the repository maintainer. Do not publish credentials, access tokens, customer information or exploit details in public issues.

Keep PostgreSQL credentials, JWT signing keys and bootstrap administrator passwords outside version control. Use HTTPS and restrict access to the database. Disable bootstrap credentials after first setup.

This is a portfolio software project. Dependency audits and local workflow tests are not a substitute for a production security assessment. Review authorization, token lifecycle, rate limiting, concurrency and deployment configuration before exposing a running instance to the internet.
