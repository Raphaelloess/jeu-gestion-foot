# Requêtes demandées par Art et Conception (lancées par le CEO)

## « keyboard shortcuts focus visible » (ux)
### Result 1
- **Issue:** Focus States
- **Description:** Keyboard focus, including controls inside a modal, needs a visible indicator
- **Do:** Use a visible focus ring on every interactive control, including modal controls
- **Don't:** Remove focus outline without replacement
- **Severity:** High
### Result 2
- **Issue:** Focus Not Obscured (Enhanced)
- **Description:** WCAG 2.2 AAA requires keyboard focus to remain fully visible
- **Do:** Keep the entire focused component unobscured by author-created content
- **Don't:** Present this enhanced AAA criterion as an AA requirement or allow persistent UI to hide any part of focus
- **Severity:** Medium
### Result 3
- **Issue:** Focus Not Obscured (Minimum)

## « empty state message » (ux)
### Result 1
- **Issue:** Empty States
- **Description:** Guide users when no content exists
- **Do:** Show helpful message and action
- **Don't:** Blank empty screens
- **Severity:** Medium
### Result 2
- **Issue:** Active State
- **Description:** Current page/section should be visually indicated
- **Do:** Highlight active nav item with color/underline
- **Don't:** No visual feedback on current location
- **Severity:** Medium
### Result 3
- **Issue:** Deep Linking

## « multi select bulk actions » (ux)
### Result 1
- **Issue:** Bulk Actions
- **Description:** Editing one by one is tedious
- **Do:** Allow multi-select and bulk edit
- **Don't:** Single row actions only
- **Severity:** Low
### Result 2
- **Issue:** Progress Indicators
- **Description:** Show progress for multi-step processes
- **Do:** Step indicators or progress bar
- **Don't:** No indication of progress
- **Severity:** Medium
### Result 3
- **Issue:** Heading Line Balance

## « tooltip hover delay » (ux)
### Result 1
- **Issue:** Tap Delay
- **Description:** 300ms tap delay feels laggy
- **Do:** Use touch-action CSS or fastclick
- **Don't:** Default mobile tap handling
- **Severity:** Medium
### Result 2
- **Issue:** Hover vs Tap
- **Description:** Hover effects don't work on touch devices
- **Do:** Use click/tap for primary interactions
- **Don't:** Rely only on hover for important actions
- **Severity:** High
### Result 3
- **Issue:** Hover States

## « chart projection dashed line » (chart)
### Result 1
- **Keywords:** forecast, prediction, confidence, band, projection, estimate, accessible chart, keyboard accessible chart
### Result 2
- **Keywords:** trend, time-series, line, growth, timeline, progress, accessible chart, keyboard accessible chart
### Result 3
- **Keywords:** 3d, spatial, immersive, terrain, molecular, volumetric, point-cloud, accessible chart, keyboard accessible chart

## « tab navigation active indicator » (ux)
### Result 1
- **Issue:** Active State
- **Description:** Current page/section should be visually indicated
- **Do:** Highlight active nav item with color/underline
- **Don't:** No visual feedback on current location
- **Severity:** Medium
### Result 2
- **Issue:** Active States
- **Description:** Show immediate feedback on press/click
- **Do:** Add pressed/active state visual change
- **Don't:** No feedback during interaction
- **Severity:** Medium
### Result 3
- **Issue:** Sticky Navigation

## « focus ring visible keyboard » (ux)
### Result 1
- **Issue:** Focus States
- **Description:** Keyboard focus, including controls inside a modal, needs a visible indicator
- **Do:** Use a visible focus ring on every interactive control, including modal controls
- **Don't:** Remove focus outline without replacement
- **Severity:** High
### Result 2
- **Issue:** Focus Not Obscured (Enhanced)
- **Description:** WCAG 2.2 AAA requires keyboard focus to remain fully visible
- **Do:** Keep the entire focused component unobscured by author-created content
- **Don't:** Present this enhanced AAA criterion as an AA requirement or allow persistent UI to hide any part of focus
- **Severity:** Medium
### Result 3
- **Issue:** Focus Not Obscured (Minimum)

## « button hover pressed disabled » (ux)
### Result 1
- **Issue:** Submit Button Not Pre-Disabled
- **Description:** A submit button disabled until the form is valid hides what is missing, and disabled buttons have poor contrast
- **Do:** Keep submit enabled and validate on click so the errors show what to fix; disable it only while the request is in flight, with a spinner, and send an idempotency key so a double click creates one record
- **Don't:** Disable submit until every field passes, or leave it clickable with no in-flight guard
- **Severity:** Medium
### Result 2
- **Issue:** Hover vs Tap
- **Description:** Hover effects don't work on touch devices
- **Do:** Use click/tap for primary interactions
- **Don't:** Rely only on hover for important actions
- **Severity:** High
### Result 3
- **Issue:** Back Button

## « color blind safe status » (color)
### Result 1
- **Product Type:** Smart Home/IoT Dashboard
### Result 2
- **Product Type:** Childcare/Daycare
### Result 3
- **Product Type:** Status Page / Incident Management

## « grain texture flat paper » (style)
### Result 1
- **Style Category:** E-Ink / Paper
- **Keywords:** Paper-like, matte, high contrast, texture, reading, calm, slow tech, monochrome
- **Best For:** Reading apps, digital newspapers, minimal journals, distraction-free writing, slow-living brands
- **AI Prompt Keywords:** Design an e-ink/paper style interface. Use: high contrast black on off-white, paper texture, no animations (instant transitions), reading-focused, minimal UI chrome, distraction-free, calm aesthetic, monochrome.
- **CSS/Technical Keywords:** background: #FDFBF7 (paper white), color: #1A1A1A, transition: none, font-family: serif for reading, no gradients, border: 1px solid #E0E0E0, texture overlay (noise)
### Result 2
- **Style Category:** Skeuomorphism
- **Keywords:** Realistic, texture, depth, 3D appearance, real-world metaphors, shadows, gradients, tactile, detailed, material
- **Best For:** Legacy apps, gaming, immersive storytelling, premium products, luxury, realistic simulations, education
- **AI Prompt Keywords:** Design a realistic, textured interface with 3D depth, real-world metaphors (leather, wood, metal), complex gradients (8-12 stops), realistic shadows, grain/texture overlays, tactile press animations. Perfect for premium/luxury products.
- **CSS/Technical Keywords:** background: complex gradient (8-12 stops), box-shadow: realistic multi-layer, background-image: texture overlay (noise, grain), filter: drop-shadow, transform: scale on press (300-500ms)
### Result 3
- **Style Category:** Flat Design

## « line icons stroke consistent » (icons)

## « reduced motion transition » (ux)
### Result 1
- **Issue:** Reduced Motion
- **Description:** Respect user's motion preferences
- **Do:** Check prefers-reduced-motion media query
- **Don't:** Ignore accessibility motion settings
- **Severity:** High
### Result 2
- **Issue:** Map Camera Reduced Motion
- **Description:** Animated map camera moves such as flyTo tours, spinning globes and looping map animations can trigger vestibular symptoms
- **Do:** Keep MapLibre and Mapbox camera moves non-essential so the library skips them under prefers-reduced-motion; check prefers-reduced-motion yourself for custom loops (globe spin, Leaflet flyTo, deck.gl or Cesium flights) and jump instead of fly; give continuous map animation a pause control
- **Don't:** Mark decorative flights essential: true or start a requestAnimationFrame camera loop regardless of the motion setting
- **Severity:** Medium
### Result 3
- **Issue:** Excessive Motion

## « sticky table header row selection » (ux)
### Result 1
- **Issue:** Sticky Navigation
- **Description:** Fixed nav should not obscure content
- **Do:** Add padding-top to body equal to nav height
- **Don't:** Let nav overlap first section content
- **Severity:** Medium
### Result 2
- **Issue:** Table Handling
- **Description:** Tables can overflow on mobile
- **Do:** Use horizontal scroll or card layout
- **Don't:** Wide tables breaking layout
- **Severity:** Medium
### Result 3
- **Issue:** Map Keyboard and Non-Drag Navigation
