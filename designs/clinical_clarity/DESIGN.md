---
name: Clinical Clarity
colors:
  surface: '#f8f9ff'
  surface-dim: '#cbdbf5'
  surface-bright: '#f8f9ff'
  surface-container-lowest: '#ffffff'
  surface-container-low: '#eff4ff'
  surface-container: '#e5eeff'
  surface-container-high: '#dce9ff'
  surface-container-highest: '#d3e4fe'
  on-surface: '#0b1c30'
  on-surface-variant: '#414750'
  inverse-surface: '#213145'
  inverse-on-surface: '#eaf1ff'
  outline: '#727781'
  outline-variant: '#c1c7d2'
  surface-tint: '#1b60a2'
  primary: '#003e6f'
  on-primary: '#ffffff'
  primary-container: '#005596'
  on-primary-container: '#a4caff'
  inverse-primary: '#a2c9ff'
  secondary: '#5c5f61'
  on-secondary: '#ffffff'
  secondary-container: '#e0e3e5'
  on-secondary-container: '#626567'
  tertiary: '#00462e'
  on-tertiary: '#ffffff'
  tertiary-container: '#006041'
  on-tertiary-container: '#50e0a4'
  error: '#ba1a1a'
  on-error: '#ffffff'
  error-container: '#ffdad6'
  on-error-container: '#93000a'
  primary-fixed: '#d3e4ff'
  primary-fixed-dim: '#a2c9ff'
  on-primary-fixed: '#001c38'
  on-primary-fixed-variant: '#004881'
  secondary-fixed: '#e0e3e5'
  secondary-fixed-dim: '#c4c7c9'
  on-secondary-fixed: '#191c1e'
  on-secondary-fixed-variant: '#444749'
  tertiary-fixed: '#6ffbbe'
  tertiary-fixed-dim: '#4edea3'
  on-tertiary-fixed: '#002113'
  on-tertiary-fixed-variant: '#005236'
  background: '#f8f9ff'
  on-background: '#0b1c30'
  surface-variant: '#d3e4fe'
typography:
  display-lg:
    fontFamily: Inter
    fontSize: 32px
    fontWeight: '700'
    lineHeight: 40px
    letterSpacing: -0.02em
  headline-md:
    fontFamily: Inter
    fontSize: 24px
    fontWeight: '600'
    lineHeight: 32px
    letterSpacing: -0.01em
  headline-sm:
    fontFamily: Inter
    fontSize: 20px
    fontWeight: '600'
    lineHeight: 28px
  body-lg:
    fontFamily: Inter
    fontSize: 16px
    fontWeight: '400'
    lineHeight: 24px
  body-md:
    fontFamily: Inter
    fontSize: 14px
    fontWeight: '400'
    lineHeight: 20px
  body-sm:
    fontFamily: Inter
    fontSize: 13px
    fontWeight: '400'
    lineHeight: 18px
  label-bold:
    fontFamily: Inter
    fontSize: 12px
    fontWeight: '600'
    lineHeight: 16px
  label-md:
    fontFamily: Inter
    fontSize: 12px
    fontWeight: '500'
    lineHeight: 16px
  data-tabular:
    fontFamily: Inter
    fontSize: 14px
    fontWeight: '500'
    lineHeight: 20px
rounded:
  sm: 0.25rem
  DEFAULT: 0.5rem
  md: 0.75rem
  lg: 1rem
  xl: 1.5rem
  full: 9999px
spacing:
  base: 4px
  xs: 4px
  sm: 8px
  md: 16px
  lg: 24px
  xl: 32px
  gutter: 20px
  margin-mobile: 16px
  margin-desktop: 32px
---

## Brand & Style

This design system is engineered for high-stakes medical environments where cognitive load must be minimized. The personality is **Reliable, Efficient, and Clinical**, prioritizing function over flourish. It adopts a **Corporate / Modern** aesthetic that borrows the structural integrity of enterprise software while integrating the warmth of modern healthcare interfaces.

The target audience includes physicians, nurses, and administrative staff who require rapid data entry and retrieval. To support this, the system utilizes high-contrast information density, a calm color palette to reduce eye strain during long shifts, and a clear visual hierarchy that guides the user through complex patient records and clinical workflows.

## Colors

The palette is anchored by **Trustworthy Medical Blue**, a deep, stable hue that evokes professional authority. 

- **Primary Blue (#005596):** Reserved for primary actions, active navigation states, and essential brand touchpoints.
- **Surface & Backgrounds:** A range of cool grays (Secondary) creates "clean" zones. Use `#FFFFFF` for content cards and `#F8FAFC` for page backgrounds to provide subtle separation without harsh lines.
- **Semantic Colors:** Green (Success/Stable), Amber (Warning/Observation), and Red (Critical/Emergency) are vital for patient triaging. These must be used sparingly to ensure they retain their urgency.
- **Text:** High-contrast charcoal (#1E293B) is used for primary body text to ensure maximum legibility against white backgrounds.

## Typography

The typography system utilizes **Inter**, selected for its exceptional legibility, tall x-height, and robust support for Vietnamese diacritics. 

In a medical context, clarity of data is paramount. For patient vitals and numerical charts, use the `data-tabular` style which enables tabular figures to ensure columns of numbers align perfectly for quick scanning.

- **Scale:** Information density is handled by using `body-md` as the default for EHR entries, while `body-sm` is reserved for metadata and secondary labels.
- **Vietnamese Support:** Ensure the `font-display: swap` property is used and that the specific Vietnamese character range is preloaded to prevent layout shifts during clinical use.

## Layout & Spacing

The layout employs a **12-column Fluid Grid** for desktop views, optimized for wide-screen monitors commonly found in nurse stations. 

- **Desktop:** 12 columns with 24px gutters. Sidebars for navigation and patient summary should be fixed (approx. 280px) while the central clinical workspace remains fluid.
- **Tablet:** 8 columns with 16px gutters. Transition to a collapsed sidebar (icon-only) to maximize horizontal space for charts.
- **Mobile:** 4 columns with 16px margins. Primary use case for mobile is quick status checks and notifications; complex data entry should be discouraged on this form factor.
- **Spacing Rhythm:** An 8px linear scale is used for component relationships, while a 4px "half-step" is permitted for tight data tables and form groupings.

## Elevation & Depth

This design system uses **Tonal Layers** combined with **Ambient Shadows** to define the stack order of information without creating visual clutter.

- **Level 0 (Surface):** Page background (#F8FAFC). No shadow.
- **Level 1 (Cards/Sections):** White background (#FFFFFF). 1px border (#E2E8F0) and a very soft, diffused shadow (0px 2px 4px rgba(0, 0, 0, 0.05)).
- **Level 2 (Popovers/Dropdowns):** Elevated for focus. Shadow (0px 10px 15px -3px rgba(0, 85, 150, 0.1)). Use a subtle blue tint in the shadow to maintain brand cohesion.
- **Level 3 (Modals):** Maximum elevation with a background backdrop blur (4px) to recede the clinical dashboard and focus the user on the critical task at hand.

## Shapes

The shape language utilizes a **Rounded** (8px-12px) philosophy to soften the clinical environment and make the software feel more approachable.

- **Standard Elements (Buttons, Inputs):** 8px corner radius.
- **Containers (Cards, Modals):** 12px corner radius.
- **Selection Indicators:** Use pill-shaped (full round) radii for tags and status badges (e.g., "Active," "Discharged") to distinguish them from interactive buttons.

## Components

### Buttons
- **Primary:** Solid #005596 with white text. 8px radius. Use for "Save," "Confirm," or "Order."
- **Secondary:** White background with #005596 border and text. Use for "Cancel" or "View Details."
- **Tertiary:** Ghost style, text only. Used for less frequent actions in headers.

### Input Fields
- **Default State:** 1px border (#CBD5E1), 8px radius. Background #FFFFFF.
- **Focus State:** 2px border (#005596) with a 3px soft blue outer glow.
- **Validation:** Clear error text in #DC2626 placed immediately below the field.

### Clinical Cards
- Used for patient summaries. Should include a distinct header area with a light gray bottom border (#F1F5F9).
- Use `spacing.md` for internal padding to ensure data isn't cramped.

### Tables (Data Grids)
- Essential for EMR systems. Use alternating row stripes (Zebra striping) using #F8FAFC for readability.
- Header cells should have a weight of 600 and a subtle background (#F1F5F9).

### Status Chips
- Small, pill-shaped indicators. 
- **Urgent:** Red background (10% opacity) with Red text.
- **Stable:** Green background (10% opacity) with Green text.
- This "Soft Semantic" approach ensures color is present but not overwhelming.