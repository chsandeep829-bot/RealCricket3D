# RealCricket3D release-readiness checklist

This checklist is the acceptance gate for calling the game complete. A GitHub Actions APK build alone is not gameplay QA.

## 1. Production 3D cricketers and skeletal animation
- [ ] Add licensed, rigged Humanoid FBX assets for batter, bowler, non-striker, wicketkeeper and fielders.
- [ ] Confirm each model has a valid Avatar, weighted SkinnedMeshRenderer, materials and usable animation clips.
- [ ] Add cricket-specific batting, bowling, wicketkeeping, catching, throwing, running and diving clips.
- [ ] Import through **RealCricket3D → Import Rigged FBX Characters** and verify generated prefabs are used in the match scene.
- [ ] Confirm asset licenses allow the intended distribution. Do not use static posed meshes as animated players.

## 2. Stadium, crowd and lighting
- [ ] Replace remaining procedural stand/crowd elements with optimized licensed stadium assets where available.
- [ ] Add crowd motion/variation and verify the camera never clips through stands or sight screens.
- [ ] Test day/night lighting, shadows and visibility on low- and mid-range Android devices.

## 3. Cricket rules and match progression
- [ ] Play full T20, ODI and multi-innings Test matches from toss through result.
- [ ] Validate wides, no-balls, byes, leg-byes, boundaries, run-outs, stumpings, catches, strike rotation and over changes.
- [ ] Check innings targets, tied results, draws, wickets and overs at boundary conditions.
- [ ] Balance bowling speeds, shot timing, fielding movement and AI difficulty.

## 4. Sound and commentary
- [x] Add lightweight runtime-generated placeholder ambience and score/wicket/over/result cues.
- [ ] Replace placeholder tones with licensed crowd, bat impact, ball, umpire and stadium recordings.
- [ ] Add optional commentary and volume controls; test mute and pause behavior.

## 5. Broadcast presentation
- [ ] Verify broadcast, bowler, batting and ball-follow camera cuts on a real device.
- [ ] Add authored replay/highlight sequences and camera transitions.
- [ ] Confirm the ball remains visible and the camera does not snap or clip during catches and boundaries.

## 6. Android performance and controls
- [ ] Test low/medium/high graphics presets on multiple Android device classes.
- [ ] Profile frame time, memory, thermal behavior, loading time and battery use during a complete match.
- [ ] Verify landscape safe areas, touch targets, swipe batting, pause/resume and different screen sizes.
- [ ] Set a stable frame-rate target based on device testing rather than assuming every phone supports 60 FPS.

## 7. Release build and device QA
- [ ] Confirm the latest GitHub Actions Android build succeeds and the APK artifact is uploaded.
- [ ] Install the exact APK on a physical Android phone and complete at least one match in each format.
- [ ] Check logs for exceptions, missing references, shader/material errors and audio issues.
- [ ] Test career saves, tournament progression, app relaunch and pause/resume.
- [ ] Record tested device models, Android versions, build commit and known issues before release.

## Known limitations
- The repository does not currently contain production rigged cricket FBX assets or authored cricket animation clips.
- Runtime-generated audio is a placeholder, not recorded stadium audio or commentary.
- Online multiplayer is not implemented.
- Unity Editor visual inspection and physical-device playtesting are still required.

Do not mark a checkbox complete based only on source-code changes. Mark it complete only after the corresponding asset, build or device test has been verified.
