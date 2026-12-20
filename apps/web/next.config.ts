import type { NextConfig } from "next";

// .NET API address. In dev requests are proxied through Next so the browser
// only talks to one origin (session cookie stays first-party). In prod a
// reverse proxy routes /api instead.
const apiUrl = process.env.API_URL ?? "http://localhost:5174";

const nextConfig: NextConfig = {
  cacheComponents: true,
  rewrites() {
    return [
      {
        source: "/api/:path*",
        destination: `${apiUrl}/api/:path*`,
      },
    ];
  },
  partialPrefetching: true,
  turbopack: {
    rules: {
      "*.css": {
        loaders: ["@tailwindcss/turbopack"],
        as: "*.css",
      },
    },
  },
};

export default nextConfig;
