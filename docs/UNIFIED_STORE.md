# Unified Store

The home Store replaces Bonus Shop. Settings retains audio, profile, help, cloud save and privacy; purchases are together in Store. Restore Purchases checks permanent Google Play ownership. Consumed tools recover through saved game data.

| Product ID | Name | US base price | Type |
|---|---|---|---|
| bonus_bundle_5_each | Bonus Bundle: 5 of each tool | $5.99 | Consumable |
| brooms_3 | 3 Brooms | $2.00 | Consumable |
| magnets_3 | 3 Magnets | $2.00 | Consumable |
| drills_3 | 3 Drills | $2.99 | Consumable |
| remove_automatic_ads | Remove Automatic Ads | $4.99 | Permanent |

Prices displayed in the game come from Google Play, including regional currency. Unavailable products cannot be purchased. Each paid tool pack grants exactly three of its tool; wallet and receipt marker save together. Repeated delivery cannot duplicate the same receipt. All consumables require confirmed cloud snapshots before purchase/delivery and before store consumption for signed-in accounts. Remove Ads continues to allow optional rewarded ads.

## Create the three new products

In Play Console open Monetize with Play > Products > One-time products > Create one-time product. Use the exact IDs above. Names: 3 Brooms, 3 Magnets, 3 Drills. Descriptions: "Get 3 brooms. Unused tools stay in your inventory until used." (substitute magnets or drills). Use Digital app sales and All ages for these tool items; optional tags/icon can remain blank.

On Availability and pricing use purchase option ID `standard`, type Buy. Set the US base price from the table using Bulk edit pricing and apply regional prices. Verify the United States price, regional availability, and backwards-compatible option before saving and activating. Each purchase option must show Active. The game defines these packs as consumables; there may be no separate consumable setting in Console.

Install version 10 or newer through the same internal-testing opt-in link. License testers must see the Google Play test payment method before confirming; do not confirm a real card charge. Test one pack, verify exactly three arrive, cancel a second purchase to check nothing arrives, then test another approved purchase. Remove Ads must suppress automatic ads and preserve optional bonus ads.

## Artwork

Built-in image generation supplied `Assets/Resources/Art/Store/Tool-Atlas.png`, a transparent three-cell atlas. UI labels, quantities, cards, and prices are native Unity UI. The original generated file remains in the Codex generated_images directory.

Prompt: A single transparent game UI sprite atlas, landscape aspect 3:1. Exactly three separate cozy polished 3D illustrated tool icons in a horizontal row in equal square cells: golden straw broom with honey-brown handle and teal binding; red horseshoe magnet with cream tips; golden yellow cordless drill with gray chuck and teal battery. Warm workshop illustration, rounded forms, tactile materials, consistent soft lighting, clear silhouettes at 100 pixels. Wide transparent margins; no overlap, labels, numbers, cards, tiles, or scenery.
`Tool-Atlas-Cutout.png` is the final atlas. Built-in edit prompt: Remove all white/pale background pixels, including inside the handle and magnet. Preserve the three equal cells, tool placement and appearance; genuinely transparent cutouts without square patches.

Validation: 51 EditMode/UI/cloud checks passed; the final artwork UI check also passed. Version 10 (0.9.4) Android bundle built successfully. Native Google Play checkout still requires device testing after the new products are active.
