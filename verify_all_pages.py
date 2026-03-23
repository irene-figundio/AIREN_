import asyncio
from playwright.async_api import async_playwright
import os

async def verify():
    async with async_playwright() as p:
        browser = await p.chromium.launch()
        page = await browser.new_page()

        routes = ["/root", "/logs", "/media", "/system"]
        for route in routes:
            url = f"http://localhost:5000{route}"
            print(f"Verifying {url}...")
            try:
                await page.goto(url, wait_until="networkidle")
                filename = f"screenshot_{route.replace('/', '')}.png"
                await page.screenshot(path=filename, full_page=True)
                print(f"Saved {filename}")
            except Exception as e:
                print(f"Failed to verify {url}: {e}")

        await browser.close()

if __name__ == "__main__":
    asyncio.run(verify())
