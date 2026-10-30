# 🗡️ Retro Pixel RPG & Tamagotchi (.NET MAUI Blazor Hybrid)

A retro 8-bit pixel-art RPG and Tamagotchi survival taskmaster built for mobile devices using .NET 10 MAUI and Blazor Hybrid.

---

## 🌟 Core RPG Mechanics & Features

### 1. 📈 Level & XP System
- **Dynamic XP & Leveling:** Earn XP by completing real-life quests or defeating monsters in the dungeon.
- **Permanent Stat Growth:** Every time you level up:
  - Health (HP) is fully restored.
  - Max HP permanently increases by **+20 HP**.
  - Base Strength permanently increases by **+4 STR** and Base Defense by **+3 DEF**.
- **Level-Up Celebration Modal:** Displays a golden retro celebration modal whenever your hero levels up.

### 2. 🛡️ Old Blacksmith Master Gorak (NPC & Shop)
- **Blacksmith NPC:** Features a custom 16×16 pixel-art portrait of Master Gorak with an interactive dialogue bubble.
- **Interactive Dialogue:** Tap Master Gorak to hear forging wisdom, dungeon advice, and contextual reactions when buying or equipping gear.
- **Dual-Tab Interface:** Seamlessly switch between the **Blacksmith Shop** and **My Bag (Inventory)**.

### 3. ⚔️ Special Items, Gear & Inventory System
- **🔥 Flame Sword:** Legendary weapon forged in ancient dragonfire. Grants **+35 Attack Strength** when equipped.
- **⚔️ Iron & Mithril Swords:** Progressive weapon upgrades (+8 STR and +20 STR).
- **🛡️ Armor (Leather & Knight Plate):** Equipable armor providing permanent defense boosts (+5 DEF and +15 DEF).
- **💣 Black Bomb:** Single-use explosive that can be thrown at dungeon monsters for **85 massive blast damage**.
- **🧪 Greater Health Potion:** Instantly restores **+50 HP** during dungeon combat.
- **Single-Slot Equipment Rule:** Equip up to 1 weapon and 1 armor piece at a time; equipping a new item automatically unequips the previous one.

### 4. 🏕️ Camp & Tamagotchi Survival Mechanics
- Live Health (HP), Hunger, Stamina, and XP retro pixel bars.
- Rest by the campfire (`REST`) or feed your hero (`FEED`) using food supplies earned from quests and loot.
- Time-based passive hunger decay and stamina regeneration loop.

### 5. 🗺️ Dungeon Expeditions & Turn-Based Combat
- **Send to Dungeon (Auto Expedition):** Spend Stamina to send your hero on an automated timed dungeon expedition to earn gold, XP, and bonus food.
- **Manual Battle (Turn-Based Combat):** Fight scaling floor monsters (Green Slime, Cave Goblin, Skeleton Guard) with Attack, Defend, Bomb, Potion, and Flee actions.

---

## 🏗️ Architecture & Tech Stack

- **Framework:** .NET 10 MAUI (Blazor Hybrid)
- **Database:** SQLite (`sqlite-net-pcl`) with `Characters`, `Quests`, and `GameItems` tables.
- **Graphics:** Pure procedural vector SVG pixel-art engine (`PixelSprite`) with zero external image overhead.
- **UI Components:** Reusable retro pixel widgets (`PixelBox`, `PixelButton`, `PixelBar`, `PixelSprite`).
- **Resilience:** Protected event handling and `<ErrorBoundary>` guards to keep the Blazor circuit stable.

---

## 📱 Build & Deploy on Android

```bash
# 1. Build standalone Android APK
dotnet build -f net10.0-android -p:TargetFrameworks=net10.0-android

# 2. Install APK on connected device
adb install -r "bin/Debug/net10.0-android/com.companyname.app-Signed.apk"

# 3. Launch the application
adb shell am start -n com.companyname.app/crc64a27fdd34899c7945.MainActivity
```
