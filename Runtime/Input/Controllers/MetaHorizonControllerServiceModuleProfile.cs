// Copyright (c) Reality Collective. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using RealityToolkit.Definitions.Controllers;
using RealityToolkit.Input.Definitions;

namespace RealityToolkit.MetaHorizon.Input.Controllers
{
    /// <summary>
    /// Configuration profile for Meta controllers.
    /// </summary>
    public class MetaHorizonControllerServiceModuleProfile : BaseControllerServiceModuleProfile
    {
        public override ControllerDefinition[] GetDefaultControllerOptions()
        {
            return new[]
            {
                new ControllerDefinition(typeof(MetaHorizonTouchController), Handedness.Left),
                new ControllerDefinition(typeof(MetaHorizonTouchController), Handedness.Right),
                new ControllerDefinition(typeof(MetaHorizonHandTrackingController), Handedness.Left),
                new ControllerDefinition(typeof(MetaHorizonHandTrackingController), Handedness.Right)
            };
        }
    }
}