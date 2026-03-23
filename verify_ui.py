import asyncio
from playwright.async_api import async_playwright

async def run():
    async with async_playwright() as p:
        browser = await p.chromium.launch()
        context = await browser.new_context(viewport={'width': 1920, 'height': 1080})
        page = await context.new_page()

        try:
            # Test Index
            print("Checking Index...")
            await page.goto("http://localhost:5000", timeout=60000)
            await page.wait_for_selector("nav[data-purpose='main-nav']")
            await page.screenshot(path="v_index.png")

            # Test Logs
            print("Checking Logs...")
            await page.click("text=/logs")
            await page.wait_for_url("**/Home/Logs")
            await page.wait_for_selector("h1:has-text('SYSTEM_LOGS')")
            await page.screenshot(path="v_logs.png")

            # Test Media
            print("Checking Media...")
            await page.click("text=/media")
            await page.wait_for_url("**/Home/Media")
            await page.wait_for_selector("section[data-purpose='latest-release']")
            await page.wait_for_selector("section[data-purpose='art-preview']")
            await page.screenshot(path="v_media.png")

            # Test System
            print("Checking System...")
            await page.click("text=/system")
            await page.wait_for_url("**/Home/System")
            await page.wait_for_selector("h1:has-text('SYSTEM_STATUS')")
            await page.screenshot(path="v_system.png")

            print("Verification successful.")
        except Exception as e:
            print(f"Error during verification: {e}")
            await page.screenshot(path="v_error.png")

        await browser.close()

if __name__ == "__main__":
    asyncio.run(run())
