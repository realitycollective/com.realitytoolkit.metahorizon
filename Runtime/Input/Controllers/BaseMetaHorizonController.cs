// Copyright (c) Reality Collective. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using RealityToolkit.Definitions.Controllers;
using RealityToolkit.Definitions.Devices;
using RealityToolkit.Input.Controllers;
using RealityToolkit.Input.Definitions;
using RealityToolkit.Input.Interfaces.Modules;
using UnityEngine.XR;

namespace RealityToolkit.MetaHorizon.Input.Controllers
{
    public abstract class BaseMetaHorizonController : BaseController
    {
        /// <inheritdoc />
        protected BaseMetaHorizonController() { }

        /// <inheritdoc />
        protected BaseMetaHorizonController(IControllerServiceModule controllerServiceModule, InputDevice inputDevice, TrackingState trackingState, Handedness controllerHandedness, ControllerProfile controllerMappingProfile)
            : base(controllerServiceModule, inputDevice, trackingState, controllerHandedness, controllerMappingProfile)
        {

        }
    }
}
