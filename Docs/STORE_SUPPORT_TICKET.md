# Partner Center support ticket: WinMD missing from Store search

Draft written 2026-12-09. Send it from Partner Center > Help + support > "Apps and games" (topic: Store listing /
discoverability) only after submission 4 is published and the search has been checked again. Fill in the
date of that check before sending.

---

**Subject:** Published app WinMD (9P8C7S5SD3VP) does not appear in Microsoft Store search or on the publisher page

Hello,

My app **WinMD** (Store ID **9P8C7S5SD3VP**, publisher display name **toevi**, package identity `toevi.WinMD`)
is published and shows the status "In the Microsoft Store" in Partner Center, but customers cannot find it.

**What works**

- The product page opens and the app can be installed:
  https://apps.microsoft.com/detail/9P8C7S5SD3VP (Get button present).
- The Store deep link `ms-windows-store://pdp/?productid=9P8C7S5SD3VP` works.

**What does not work**

- Searching for "WinMD" in the Microsoft Store app and on apps.microsoft.com does not return the app
  (checked in the PL and US markets).
- The publisher page https://apps.microsoft.com/search/publisher?name=toevi lists my other two apps,
  RadioA for Windows (9NJPCB908XPS) and CUE Divider (9NPGD35441F4), but not WinMD.
- The other two apps from the same account are the first search result for their own names, so the problem
  seems specific to this product.

**Timeline**

- 2026-12-07: first submission sent; published on 2026-12-08.
- 2026-12-08: update 1.2.0.0 (submission 2) published.
- 2026-12-09: submission 3 (listing change only) published; submission 4 sent with
  "Publish as soon as it passes certification".
- 2026-12-09: submission 4 published; both WinMD and CUE Divider re-published the same day with identical settings. CUE Divider is still the first search result for its name, WinMD is still missing from search and from the publisher page.

**Settings I have checked (Pricing and availability)**

- Markets: all worldwide markets.
- Visibility: Public audience; "Make this product available and discoverable in the Microsoft Store".
- Schedule: Release "as soon as possible", Stop acquisition "never", no market-specific schedule.
  These are the same settings as CUE Divider, which is searchable.
- Keywords set in the en-US listing: markdown; markdown editor; md viewer; readme editor; markdown preview;
  md to pdf; text editor.

Could you please check whether the product is excluded from the search index or the publisher page, and
re-index it if needed? If there is a setting I have missed, please let me know which one.

Thank you,
toevi
