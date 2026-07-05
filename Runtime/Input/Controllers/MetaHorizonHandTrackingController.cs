// Copyright (c) Reality Collective. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using RealityToolkit.Definitions.Controllers;
using RealityToolkit.Definitions.Devices;
using RealityToolkit.Input.Definitions;
using RealityToolkit.Input.Interfaces.Modules;
using UnityEngine.XR;

namespace RealityToolkit.MetaHorizon.Input.Controllers
{
    [System.Runtime.InteropServices.Guid("73b5686b-e8c1-4ee0-a77c-62fdbd46540b")]
    public class MetaHorizonHandTrackingController : BaseMetaHorizonController
    {
        /// <inheritdoc />
        public MetaHorizonHandTrackingController() { }

        /// <inheritdoc />
        public MetaHorizonHandTrackingController(IControllerServiceModule controllerServiceModule, InputDevice inputDevice, TrackingState trackingState, Handedness controllerHandedness, ControllerProfile controllerMappingProfile)
            : base(controllerServiceModule, inputDevice, trackingState, controllerHandedness, controllerMappingProfile)
        {
        }
    }
}