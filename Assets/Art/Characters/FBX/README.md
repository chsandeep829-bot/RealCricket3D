# Rigged cricket character FBX assets

Place licensed rigged humanoid FBX files in this folder, then choose:
**RealCricket3D → Import Rigged FBX Characters**

The importer accepts only weighted SkinnedMeshRenderer models with bones, imports a Humanoid Avatar and embedded animation clips, preserves materials, and creates prefabs and Animator Controllers in the sibling Prefabs and Controllers folders.

Recommended role filenames: Batter.fbx, Bowler.fbx, NonStriker.fbx, Wicketkeeper.fbx, LeftSlipFielder.fbx, PrototypeFielder.fbx.

Expected Animator state names: Idle, Run, Batting, Bowling, Catch, Dive. State names can be changed in CricketHumanoidAnimationBridge.

Static posed meshes without a skeleton and skin weights are skipped; they cannot animate correctly.