# Mobile Game Development - Minigame Dash

Minigame Dash is a collection of minigames which you can either play one at a time to earn a highscore, or play a bunch in a row in a party gamemode and earn a highscore on that instead.
This version of the game currently only has 1 minigame, with more planned in the future.

# Installation Steps (iOS)
1. Make sure that your iPhone has previously linked to a Mac
2. Open the settings menu on your iPhone
3. Go to the Privacy & Security menu
4. Go to Developer Mode and toggle it on, you may need to restart your iPhone afterwards
5. Open this link on Safari on your iPhone: https://builds.rdsoftware.uk/i/rLF4C-tYXIXxjucXoyt4-bIO
6. Alternatively, scan this QR code with your iPhone:
<img width="232" height="235" alt="image" src="https://github.com/user-attachments/assets/0215a67a-2bb2-4645-b227-eaac5e5564b1" />

7. Tap install once you are on the website and confirm/trust any popups that show up

# Assets Used
- [Jersey 10 Font](https://fonts.google.com/specimen/Jersey+10+Charted?preview.script=Latn) - SIL Open Font License
- [Game Over Tutorial Video](https://www.youtube.com/watch?v=K4uOjb5p3Io)
- [Pause Menu Tutorial Video](https://www.youtube.com/watch?v=JivuXdrIHK0)

# Milestone Feedback
- Was told to make the game run on the phone, which it now does
- Was told to add visual flair to the game, the 'Great Job!' text now turns green when you are successful, may add more such as text shaking if I have time
- Was told to add more minigames using more phone specific features - still in the works

# Known Faults & Missing Features
- Main menu is not finished or polished at all yet
- Your highscore does not get tracked yet
- There is currently only one minigame available, with at least 2 more planned to be added
- The main 'party gamemode' is still missing due to the lack of minigames
- The current swipe minigame may replace the text with an image instead that displays an arrow if there is time at the end

# Testing Evidence
| Phone   Model | Test Case                                                                              | Expected                                                                                       | Actual                                                                        | Fault                                       | Action                                                                  |
|---------------|----------------------------------------------------------------------------------------|------------------------------------------------------------------------------------------------|-------------------------------------------------------------------------------|---------------------------------------------|-------------------------------------------------------------------------|
| iPhone 8 Plus | On the main menu,   clicking on 'Swipe Frenzy' sends you to the minigame               | Clicking on the Swipe   Frenzy button sends you to the swiping minigame                        | Nothing happens                                                               | All scenes were not built in                | Edit the build to include every scene                                   |
| iPhone 8 Plus | On the main menu,   clicking on 'Swipe Frenzy' sends you to the minigame - second test | Clicking on the Swipe   Frenzy button sends you to the swiping minigame                        | As expected                                                                   | None                                        | Pass                                                                    |
| iPhone 8 Plus | When losing focus, game should pause                                                   | Pause menu shows up and freezes time                                                           | Nothing happens                                                               | Pause script was on a   disabled object     | Mose pause script to a GameObject that is   always enabled, need retest |
| iPhone 8 Plus | When losing focus, game should pause - second   test                                   | Pause menu shows up and freezes time                                                           | Pause menu did show up and time was frozen,   but could still input an action | Input isn't paused while everything else is | Can only input actions when game isn't paused,   need retest            |
| iPhone 8 Plus | When losing focus, game should pause - third   test                                    | Pause menu shows up and freezes time                                                           | As expected                                                                   | None                                        | Pass                                                                    |
| iPhone 8 Plus | All game over buttons work                                                             | Retry puts you back in, menu button sends you   back to the menu                               | As expected                                                                   | None                                        | Pass                                                                    |
| iPhone 8 Plus | All pause menu buttons work                                                            | Resume button resumes th game and lets you carry on playing, menu button sends you to the menu | As expected                                                                   | None                                        | Pass                                                                    |
| iPhone 8 Plus | Testing phone haptic vibration                                                         | Phone vibrates on successful swipes and on game over                                           | As expected                                                                   | None                                        | Pass                                                                    |
