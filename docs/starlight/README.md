# Hyperbee Json docs site

Renders the Markdown in `docs/site` with [Starlight](https://starlight.astro.build/).
Edit pages there. This folder holds only the theme and build setup.

## Run it locally

Requires Node 22.23.4 or later.

```bash
cd docs/starlight
npm ci
npm run dev
```

Open http://localhost:4321/hyperbee.json/. Pages reload as you edit.
Restart the server after changing `title`, `parent`, or `nav_order`, because the sidebar is built at startup.

Search works only in a production build:

```bash
npm run build
npm run preview
```

## Add a page

Add a Markdown file under `docs/site` with this front matter:

```yaml
---
title: My Page
parent: JsonPath   # optional: the title of the parent page
nav_order: 5
---
```

Pushing to `main` publishes the site through `.github/workflows/deploy-gh-pages.yml`.
