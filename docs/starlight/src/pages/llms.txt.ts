import type { APIRoute } from 'astro';
import { readFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { readPages, sidebarFromFrontMatter } from '../../sidebar.mjs';

// Serves llms.txt: the summary in docs/site/llms-intro.txt, then every page in sidebar order.
// Links go to the Markdown source, which AI tools read more easily than HTML.
const content = resolve('../site');
const source = 'https://raw.githubusercontent.com/Stillpoint-Software/hyperbee.json/main/docs/site/';
const repository = 'https://github.com/Stillpoint-Software/hyperbee.json';
const packageUrl = 'https://www.nuget.org/packages/Hyperbee.Json';

type Item = { slug?: string; items?: Item[] };
const slugs = (items: Item[]): string[] =>
  items.flatMap((item) => (item.items ? slugs(item.items) : [item.slug!]));

export const GET: APIRoute = () => {
  const pages = new Map(readPages(content).map((page) => [page.slug, page]));
  const docs = slugs(sidebarFromFrontMatter(content)).map((slug) => {
    const page = pages.get(slug)!;
    const title = page.parent ? `${page.parent}: ${page.title}` : page.title;
    return `- [${title}](${source}${page.file}): ${page.description}`;
  });

  const text = [
    readFileSync(join(content, 'llms-intro.txt'), 'utf8').trim(),
    '## Docs',
    docs.join('\n'),
    '## Links',
    `- [Source](${repository})\n- [NuGet](${packageUrl})`,
  ].join('\n\n');

  return new Response(`${text}\n`, { headers: { 'Content-Type': 'text/plain; charset=utf-8' } });
};
