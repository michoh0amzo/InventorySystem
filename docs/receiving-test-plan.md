# Receiving test plan

Use a disposable database, not live inventory.

- Scan known barcode; preview must not change stock; confirm adds one.
- Scan unknown barcode; confirm is unavailable.
- Scan complete QR for new product; confirm creates product and movement.
- Scan shipment with multiple products; all quantities update together.
- Repeat the same receipt ID; stock must remain unchanged.
- Submit same receipt simultaneously from two sessions; only one may commit.
- Invalid quantity, malformed JSON, duplicate barcode, invalid foreign key: no stock change.
- Existing SKU collision: no partial update.
- Viewer and supplier tokens: receiving endpoint must return 403.
- Verify movements reference the correct products.
- Verify barcode scanner sends Enter; test USB and Bluetooth separately.
- Verify stock against concurrent sales and purchase order receiving.
