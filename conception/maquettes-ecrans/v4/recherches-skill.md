# Recherches du skill ui-ux-pro-max (lancées par le CEO pour Art et Conception, 2026-12-15)

Recommandations à confronter à nos règles (rien d'affiché comme vérité, monde fictif, polices libres, rendu humain). Rien n'est imposé.

## Requête « dark sports management game dashboard » (domaine style)
## UI Pro Max Search Results
**Domain:** style | **Query:** dark sports management game dashboard
**Source:** styles.csv | **Found:** 3 results

### Result 1
- **Style ID:** dark-mode-oled
- **Style Category:** Dark Mode (OLED)
- **Aliases:** Dark Mode
- **Status:** active
- **Parent Style ID:** 
- **Preferred Mode:** auto
- **Type:** General
- **Keywords:** Dark theme, low light, high contrast, deep black, midnight blue, eye-friendly, OLED, night mode, power efficient
- **Primary Colors:** Deep Black #000000, Dark Grey #121212, Midnight Blue #0A0E27
- **Effects & Animation:** Minimal glow (text-shadow: 0 0 10px), dark-to-light transitions, low white emission, high readability, visible focus
- **Best For:** Night-mode apps, coding platforms, entertainment, eye-strain prevention, OLED devices, low-light
- **Light Mode ✓:** not-recommended
- **Dark Mode ✓:** supported
- **Performance:** cost:low|drivers:none
- **Accessibility:** risk:low|requires:contrast-text-4.5,keyboard,visible-focus,reduced-motion
- **Framework Compatibility:** tailwind|mui|chakra
- **Complexity:** Low
- **AI Prompt Keywords:** Create an OLED-optimized dark interface with deep black (#000000), dark grey (#121212), midnight blue accents. Use minimal glow effects, vibrant neon accents (green, blue, gold, purple), high contrast text. Optimize for eye comfort and OLED power saving.
- **CSS/Technical Keywords:** background: #000000 or #121212, color: #FFFFFF or #E0E0E0, text-shadow: 0 0 10px neon-color (sparingly), filter: brightness(0.8) if needed, color-scheme: dark
- **Implementation Checklist:** ☐ Deep black #000000 or #121212, ☐ Vibrant neon accents used, ☐ Text contrast 7:1+, ☐ Minimal glow effects, ☐ OLED power optimization, ☐ No white (#FFFFFF) background
- **Design System Variables:** --bg-black: #000000, --bg-dark-grey: #121212, --text-primary: #FFFFFF, --accent-neon: neon colors, --glow-effect: minimal, --oled-optimized: true
- **rtl_level:** full

### Result 2
- **Style ID:** data-dense-dashboard
- **Style Category:** Data-Dense Dashboard
- **Aliases:** Data-Dense
- **Status:** active
- **Parent Style ID:** 
- **Preferred Mode:** auto
- **Type:** BI/Analytics
- **Keywords:** Multiple charts/widgets, data tables, KPI cards, minimal padding, grid layout, space-efficient, maximum data visibility
- **Primary Colors:** Neutral primary (light grey/white #F5F5F5), data colors (blue/green/red), dark text #333333
- **Effects & Animation:** Hover tooltips, chart zoom on click, row highlighting on hover, smooth filter animations, data loading spinners
- **Best For:** Business intelligence dashboards, financial analytics, enterprise reporting, operational dashboards, data warehousing
- **Light Mode ✓:** supported
- **Dark Mode ✓:** supported
- **Performance:** cost:low|drivers:none
- **Accessibility:** risk:low|requires:contrast-text-4.5,keyboard,visible-focus,reduced-motion
- **Framework Compatibility:** recharts|chartjs|d3

## Requête « dense data tables desktop » (domaine ux)
## UI Pro Max Search Results
**Domain:** ux | **Query:** dense data tables desktop
**Source:** ux-guidelines.csv | **Found:** 3 results

### Result 1
- **Category:** Responsive
- **Issue:** Table Handling
- **Platform:** Web
- **Description:** Tables can overflow on mobile
- **Do:** Use horizontal scroll or card layout
- **Don't:** Wide tables breaking layout
- **Code Example Good:** overflow-x-auto wrapper
- **Code Example Bad:** Table overflows viewport
- **Severity:** Medium

### Result 2
- **Category:** Data Entry
- **Issue:** Bulk Actions
- **Platform:** Web
- **Description:** Editing one by one is tedious
- **Do:** Allow multi-select and bulk edit
- **Don't:** Single row actions only
- **Code Example Good:** Checkbox column + Action bar
- **Code Example Bad:** Repeated actions per row
- **Severity:** Low

### Result 3
- **Category:** Maps
- **Issue:** Cluster Dense Map Points
- **Platform:** Web
- **Description:** Thousands of overlapping map point markers hide each other and slow map rendering at low zoom
- **Do:** Cluster points at low zoom with a count label, set clusterMaxZoom, and zoom into a cluster on click or Enter
- **Don't:** Draw tens of thousands of individual or DOM markers at every zoom level
- **Code Example Good:** map.addSource('pts', {type: 'geojson', data: url, cluster: true, clusterMaxZoom: 14, clusterRadius: 50})
- **Code Example Bad:** map.addSource('pts', {type: 'geojson', data: url}) // 200k overlapping circles
- **Severity:** Medium


## Requête « typography condensed headings editorial serif » (domaine typography)
## UI Pro Max Search Results
**Domain:** typography | **Query:** typography condensed headings editorial serif
**Source:** typography.csv | **Found:** 3 results

### Result 1
- **Font Pairing Name:** Bold Typography Mobile (Inter Poster)
- **Category:** Sans + Serif (Display) + Mono
- **Heading Font:** Inter
- **Body Font:** Playfair Display
- **Mood/Style Keywords:** bold typography, editorial, poster, near-black, vermillion, luxury, type-as-hero, manifesto, high-contrast
- **Best For:** Creative brand flagships, reading platforms, event apps, flash pages, luxury mobile experiences
- **Google Fonts URL:** https://fonts.googleapis.com/css2?family=Inter:ital,wght@0,400;0,500;0,600;0,700;0,800;1,400&family=JetBrains+Mono:wght@400&family=Playfair+Display:ital@1
- **CSS Import:** @import url('https://fonts.googleapis.com/css2?family=Inter:ital,wght@0,400;0,500;0,600;0,700;0,800;1,400&family=JetBrains+Mono:wght@400&family=Playfair+Display:ital@1&display=swap');
- **Tailwind Config:** fontFamily: { display: ['Inter', 'sans-serif'], quote: ['Playfair Display', 'serif'], mono: ['JetBrains Mono', 'monospace'] }
- **Notes:** Tri-stack: Inter 600–800 for UI and display type (letterSpacing -1.5px heroes, -0.5px subheads). Playfair Display Italic only for pull quotes. JetBrains Mono for labels and stats. Suggested scale: 12px labels, 16px body, 22px subhead, 32px section, 40px H2, 56px H1, 72px hero statement. Use lineHeig...

### Result 2
- **Font Pairing Name:** Sports/Fitness
- **Category:** Sans + Sans
- **Heading Font:** Barlow Condensed
- **Body Font:** Barlow
- **Mood/Style Keywords:** sports, fitness, athletic, energetic, condensed, action
- **Best For:** Sports, fitness, gyms, athletic brands, competition
- **Google Fonts URL:** https://fonts.googleapis.com/css2?family=Barlow+Condensed:wght@400;500;600;700&family=Barlow:wght@300;400;500;600;700&display=swap
- **CSS Import:** @import url('https://fonts.googleapis.com/css2?family=Barlow+Condensed:wght@400;500;600;700&family=Barlow:wght@300;400;500;600;700&display=swap');
- **Tailwind Config:** fontFamily: { display: ['Barlow Condensed', 'sans-serif'], body: ['Barlow', 'sans-serif'] }
- **Notes:** Condensed for impact headlines. Regular Barlow for body.

### Result 3
- **Font Pairing Name:** Minimalist Monochrome Editorial
- **Category:** Serif + Serif + Mono (Triple Stack)
- **Heading Font:** Playfair Display
- **Body Font:** Source Serif 4
- **Mood/Style Keywords:** monochrome, editorial, austere, typographic, pocket manifesto, luxury, high contrast, brutalist mobile
- **Best For:** Luxury fashion mobile apps, editorial publications, digital exhibitions, portfolio apps, high-contrast e-reader aesthetics
- **Google Fonts URL:** https://fonts.googleapis.com/css2?family=JetBrains+Mono:wght@400;500&family=Playfair+Display:ital,wght@0,400;0,700;0,900;1,400&family=Source+Serif+4:ital,wght@0,300;0,400;0,600;1,300
- **CSS Import:** @import url('https://fonts.googleapis.com/css2?family=JetBrains+Mono:wght@400;500&family=Playfair+Display:ital,wght@0,400;0,700;0,900;1,400&family=Source+Serif+4:ital,wght@0,300;0,400;0,600;1,300&display=swap');
- **Tailwind Config:** fontFamily: { display: ['Playfair Display', 'serif'], body: ['Source Serif 4', 'serif'], mono: ['JetBrains Mono', 'monospace'] }
- **Notes:** Triple stack: Playfair Display 900 tracking-tighter leading-[0.9] for heroes (text-5xl–text-6xl breaks words graphically). Source Serif 4 300–600 for body legibility. JetBrains Mono 400–500 uppercase tracking-widest for tags/dates/labels. NO UI sans-serif — 100% serif/mono.


## Requête « dark burgundy gold sports palette » (domaine color)
## UI Pro Max Search Results
**Domain:** color | **Query:** dark burgundy gold sports palette
**Source:** colors.csv | **Found:** 3 results

### Result 1
- **Product Type:** Brewery/Winery
- **Primary:** #7C2D12
- **On Primary:** #FFFFFF
- **Secondary:** #B91C1C
- **On Secondary:** #FFFFFF
- **Accent:** #A16207
- **On Accent:** #FFFFFF
- **Background:** #FEF2F2
- **Foreground:** #450A0A
- **Card:** #FFFFFF
- **Card Foreground:** #450A0A
- **Muted:** #ECEDF0
- **Muted Foreground:** #475569
- **Border:** #FECACA
- **Destructive:** #DC2626
- **On Destructive:** #FFFFFF
- **Ring:** #7C2D12
- **Notes:** Deep burgundy + craft gold [Accent adjusted from #CA8A04]

### Result 2
- **Product Type:** Sports Team/Club
- **Primary:** #DC2626
- **On Primary:** #FFFFFF
- **Secondary:** #EF4444
- **On Secondary:** #000000
- **Accent:** #DC2626
- **On Accent:** #FFFFFF
- **Background:** #FEF2F2
- **Foreground:** #7F1D1D
- **Card:** #FFFFFF
- **Card Foreground:** #7F1D1D
- **Muted:** #F0EDF1
- **Muted Foreground:** #475569
- **Border:** #FECACA
- **Destructive:** #DC2626
- **On Destructive:** #FFFFFF
- **Ring:** #DC2626
- **Notes:** Team red + championship gold [Accent adjusted from #FBBF24]

### Result 3

## Requête « table readability sorting dense » (domaine ux)
## UI Pro Max Search Results
**Domain:** ux | **Query:** table readability sorting dense
**Source:** ux-guidelines.csv | **Found:** 3 results

### Result 1
- **Category:** Responsive
- **Issue:** Table Handling
- **Platform:** Web
- **Description:** Tables can overflow on mobile
- **Do:** Use horizontal scroll or card layout
- **Don't:** Wide tables breaking layout
- **Code Example Good:** overflow-x-auto wrapper
- **Code Example Bad:** Table overflows viewport
- **Severity:** Medium

### Result 2
- **Category:** Content
- **Issue:** Number Formatting
- **Platform:** All
- **Description:** Format large numbers for readability
- **Do:** Use thousand separators or abbreviations
- **Don't:** Long unformatted numbers
- **Code Example Good:** 1.2K or 1,234
- **Code Example Bad:** 1234567
- **Severity:** Low

### Result 3
- **Category:** Typography
- **Issue:** Line Height
- **Platform:** All
- **Description:** Adequate line height improves readability
- **Do:** Use 1.5-1.75 for body text
- **Don't:** Cramped or excessive line height
- **Code Example Good:** leading-relaxed (1.625)
- **Code Example Bad:** leading-none (1)
- **Severity:** Medium


## Requête « focus hierarchy visual weight » (domaine ux)
## UI Pro Max Search Results
**Domain:** ux | **Query:** focus hierarchy visual weight
**Source:** ux-guidelines.csv | **Found:** 3 results

### Result 1
- **Category:** Interaction
- **Issue:** Hover States
- **Platform:** Web
- **Description:** Visual feedback on interactive elements
- **Do:** Change cursor and add subtle visual change
- **Don't:** No hover feedback on clickable elements
- **Code Example Good:** hover:bg-gray-100 cursor-pointer
- **Code Example Bad:** No hover style
- **Severity:** Medium

### Result 2
- **Category:** Sustainability
- **Issue:** Asset Weight
- **Platform:** Web
- **Description:** Heavy 3D/Image assets increase carbon footprint
- **Do:** Compress and lazy load 3D models
- **Don't:** Load 50MB textures
- **Code Example Good:** Draco compression
- **Code Example Bad:** Raw .obj files
- **Severity:** Medium

### Result 3
- **Category:** Navigation
- **Issue:** Breadcrumbs
- **Platform:** Web
- **Description:** Show user location in site hierarchy
- **Do:** Use for sites with 3+ levels of depth
- **Don't:** Use for flat single-level sites
- **Code Example Good:** Home > Category > Product
- **Code Example Bad:** Only on deep nested pages
- **Severity:** Low


## Requête « line chart finance trend accessible » (domaine chart)
## UI Pro Max Search Results
**Domain:** chart | **Query:** line chart finance trend accessible
**Source:** charts.csv | **Found:** 3 results

### Result 1
- **Data Type:** Trend Over Time
- **Keywords:** trend, time-series, line, growth, timeline, progress, accessible chart, keyboard accessible chart
- **Best Chart Type:** Line Chart
- **Secondary Options:** Area Chart, Smooth Area
- **When to Use:** Data has a time axis; user needs to observe rise/fall trends or rate of change over a continuous period
- **When NOT to Use:** Fewer than 4 data points (use stat card); more than 6 series (visual noise); no time dimension exists
- **Data Volume Threshold:** <1000 pts: SVG; ≥1000 pts: Canvas + downsampling; >10000: aggregate to intervals
- **Color Guidance:** Primary: #0080FF. Multiple series: distinct colors + distinct line styles. Fill: 20% opacity
- **Accessibility Grade:** deprecated: use Accessibility Risk
- **Accessibility Risk:** risk:low
- **Accessibility Notes:** Use solid, dashed, and dotted line styles plus direct series labels; never distinguish series by hue alone.
- **A11y Fallback:** Visible data table plus concise trend summary. Keyboard: focus reveals hover values; +/- buttons zoom; Reset restores the full range.
- **Library Recommendation:** Chart.js, Recharts, ApexCharts
- **Interactive Level:** Hover + Zoom

### Result 2
- **Data Type:** Stock / Trading OHLC
- **Keywords:** stock, trading, ohlc, candlestick, finance, price, volume, accessible chart, keyboard accessible chart
- **Best Chart Type:** Candlestick Chart
- **Secondary Options:** OHLC Bar, Heikin-Ashi
- **When to Use:** Financial time-series with Open/High/Low/Close data; trading or investment product context only
- **When NOT to Use:** Non-financial audience; no OHLC data available (use line chart); accessibility-first context
- **Data Volume Threshold:** Real-time: Canvas required. Historical: paginate by time range. Max 500 candles visible at once
- **Color Guidance:** Bullish: #26A69A. Bearish: #EF5350. Volume bars: 40% opacity below. Body fill vs hollow for OHLC style
- **Accessibility Grade:** deprecated: use Accessibility Risk
- **Accessibility Risk:** risk:conditional
- **Accessibility Notes:** Use filled versus hollow candles and OHLC text values; bullish/bearish meaning cannot depend on color. Do not rely on color alone.
- **A11y Fallback:** Sortable OHLC table plus daily-change summary. Keyboard: focus reveals candle values; +/- buttons zoom; Reset restores range; live updates do not steal focus.
- **Library Recommendation:** Lightweight Charts (TradingView), ApexCharts
- **Interactive Level:** Real-time + Hover + Zoom

### Result 3
- **Data Type:** Real-Time Streaming
- **Keywords:** streaming, real-time, ticker, live, velocity, pulse, monitoring, accessible chart, keyboard accessible chart
- **Best Chart Type:** Streaming Area Chart
- **Secondary Options:** Ticker Tape, Moving Gauge
- **When to Use:** Live monitoring dashboards; IoT/ops data updating at ≥1 Hz; user needs current value at a glance
- **When NOT to Use:** Update frequency < 1/min (use periodic-refresh line chart); flashing content without reduced-motion support
- **Data Volume Threshold:** Canvas/WebGL required. Buffer last 60–300s of data. Downsample older data on scroll
- **Color Guidance:** Current pulse: #00FF00 (dark theme) or #0080FF (light theme). History: fading opacity. Grid: dark background
