// Renders the Mermaid graphs in the reader's light or dark theme.
const prefersDark = window.matchMedia("(prefers-color-scheme: dark)").matches;
mermaid.initialize({ startOnLoad: true, theme: prefersDark ? "dark" : "default" });
