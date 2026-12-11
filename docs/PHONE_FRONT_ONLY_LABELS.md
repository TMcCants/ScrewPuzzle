# Front-only Phone labels

December 10, 2026: Telephone dial labels now use the existing RegisterDepthText shader instead of Unity's default font material. Cull Back hides reversed text and ZTest LEqual keeps text behind nearer solid model parts. The labels retain their local dial positions, rotations, font, size, color, and plate parent. A shared material is registered with the bootstrap's existing disposal list and follows font atlas rebuilds. No screw layouts, progression, rewards, ads or bonus grants change.

Regression: WorkshopPhoneLabelTests renders a real Phone label from front/side/rear and behind an opaque cover. Front must remain readable; rear and occluded views must have zero label pixels. WorkshopJackPhoneGeometryTests.PhonePhysicalBlockingDoesNotChangeWhenRotated checks screw accessibility through model rotations.

Clock remains pending identification: this project has no campaign board named Clock. Confirm the tester's level number/collection or screenshot before changing a second model. No replacement tester bundle has been built for this change yet.

Final verification: both the real-label rendering test and Phone physical blocking rotation test passed (2/2). Results: Logs/PhoneLabelFinalTests.xml.

Follow-up (version 13 / 0.9.7): tester screenshot showed rear text on the full 114-screw Phone despite the earlier isolated shader test. Added explicit renderer visibility from the actual game camera: hide back-facing labels and labels obscured by a solid Phone part. Ignore screw tap proxies for this visibility check. This supplements the one-sided depth-tested shader and survives font material replacement. The screenshot alone does not establish the exact Android material-reset cause.

New full-model test checks both current palette profiles (-8100/-8105), actual camera rotations, a simulated font-material reset, all 114 screws retained, and zero removals. Full-model and physical blocking checks passed (2/2). Front and rear renders visually inspected: Logs/Phone114-FrontLabelsFixed.png and Logs/Phone114-BackLabelsFixed.png. No Android device is connected here, so tester-device confirmation remains necessary.
