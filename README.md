# Dim-Clock-Nightstand-Utility
This application is a lightweight, self-contained desktop clock utility designed for low-light environments (e.g., nightstand or dim room use). It renders a minimalist analog clock face, temporarily dims screen brightness, and restores normal display settings upon exit.

Display & Power Management: Invokes Win32 kernel API (SetThreadExecutionState) to temporarily block system sleep while the clock is displayed.

WMI Brightness Control: Uses root\WMI (WmiMonitorBrightnessMethods) to temporarily dim screen brightness for low-light viewing, cleanly restoring original brightness levels when closed.

Full-Screen Presentation: Maximizes a borderless, top-most window (TopMost, hidden taskbar/cursor) to present a clean full-screen clock UI.

<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/ce026568-9349-403c-acdf-722a3191aa97" />
