# CourseyAuditor (CLI) — Website Audit Tool

A modular **C#/.NET CLI** that crawls a website (within safe limits), runs a set of practical checks (SEO, accessibility heuristics, link integrity, asset weight, performance signals), and generates **client-friendly** reports.

> **Scope note:** This tool uses **HTML-response heuristics**. It does not execute JavaScript or run Lighthouse/headless browser audits.

---

## Why this exists
- Produce **actionable** website audits you can hand to a client (Markdown now, PDF later)
- Build a reusable internal tool for **Coursey.Codes**
- Showcase clean architecture: async crawling, modular checks, DI, testing

---

## Features (MVP)
- **Controlled crawler**
  - Same-host crawl (default)
  - Depth + page limits
  - Concurrency + timeouts
  - URL normalization + deduping
- **Checks**
  - SEO Basics
  - Accessibility Heuristics (lite)
  - Link Integrity (broken links + redirect chains)
  - Asset Weight Heuristics
  - Performance Signals (heuristic timing/bytes)
- **Reports**
  - `audit.json` (versioned schema)
  - `audit.md` (client-readable summary + recommendations)
- **Scoring**
  - Weighted severity penalties → score (0–100)
  - Top issues + quick wins

---

## CLI Usage

### Audit a site
```bash
coursey-audit audit https://example.com --depth 2 --max-pages 50 --out ./reports

