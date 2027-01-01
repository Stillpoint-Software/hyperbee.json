import { defineConfig } from 'astro/config';
import starlight from '@astrojs/starlight';
import { fileURLToPath } from 'node:url';
import { sidebarFromFrontMatter } from './sidebar.mjs';

const content = fileURLToPath(new URL('../site', import.meta.url));

export default defineConfig({
  site: 'https://stillpoint-software.github.io',
  base: '/hyperbee.json',
  // Emit jsonpointer.html rather than jsonpointer/index.html, so published links keep working.
  build: { format: 'file' },
  // These pages are now part of the JSON Path benchmarks page.
  redirects: {
    '/benchmarks/queries': '/hyperbee.json/benchmarks/jsonpath.html#time-per-query',
    '/benchmarks/method': '/hyperbee.json/benchmarks/jsonpath.html#how-it-was-measured',
  },
  integrations: [
    starlight({
      title: 'Hyperbee Json',
      description: 'High-performance JSONPath, JSON Pointer, JSON Patch, and JSON Diff for .NET.',
      logo: { light: './src/assets/hyperbee-light.svg', dark: './src/assets/hyperbee-dark.svg' },
      social: [
        { icon: 'github', label: 'GitHub', href: 'https://github.com/Stillpoint-Software/hyperbee.json' },
      ],
      editLink: { baseUrl: 'https://github.com/Stillpoint-Software/hyperbee.json/edit/main/docs/starlight/' },
      markdown: { processedDirs: ['../site'] },
      customCss: [
        '@fontsource-variable/outfit',
        '@fontsource-variable/jetbrains-mono',
        './src/styles/hyperbee.css',
      ],
      routeMiddleware: './src/route-data.ts',
      components: {
        PageTitle: './src/components/PageTitle.astro',
        Footer: './src/components/Footer.astro',
      },
      sidebar: sidebarFromFrontMatter(content),
    }),
  ],
});
