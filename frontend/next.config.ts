import type { NextConfig } from "next";

const BACKEND_ORIGIN = process.env.MATCHCUT_API_ORIGIN ?? "http://localhost:5200";

const nextConfig: NextConfig = {
  async rewrites() {
    return [
      {
        source: "/api/:path*",
        destination: `${BACKEND_ORIGIN}/api/:path*`,
      },
    ];
  },
  images: {
    remotePatterns: [
      {
        protocol: "http",
        hostname: "localhost",
        port: "5200",
      },
    ],
  },
};

export default nextConfig;
