// Copyright (c) Reality Collective. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using RealityCollective.ServiceFramework.Attributes;
using RealityToolkit.Input.Controllers;
using RealityToolkit.Input.Interfaces;
using System;
using UnityEngine;
using UnityEngine.XR;

namespace RealityToolkit.MetaHorizon.Input.Controllers
{
    [RuntimePlatform(typeof(MetaHorizonPlatform))]
    [System.Runtime.InteropServices.Guid("6b3f2505-9458-4494-ab03-7d79c20d338c")]
    public class MetaHorizonControllerServiceModule : BaseControllerServiceModule<BaseMetaHorizonController>, IMetaHorizonControllerServiceModule
    {
        /// <inheritdoc />
        public MetaHorizonControllerServiceModule(string name, uint priority, MetaHorizonControllerServiceModuleProfile profile, IInputService parentService)
            : base(name, priority, profile, parentService)
        {
        }

        /// <inheritdoc />
        protected override bool TryGetControllerType(InputDevice device, out Type controllerType)
        {
            // Meta Horizon controllers typically have these characteristics.
            var requiredHeldInHandCharacteristics =
                InputDeviceCharacteristics.Controller |
                InputDeviceCharacteristics.HeldInHand;

            var requiredHandTrackingCharacteristics = InputDeviceCharacteristics.HandTracking;

            var isNotHeldInHandController = (device.characteristics & requiredHeldInHandCharacteristics) != requiredHeldInHandCharacteristics;
            var isNotHandTrackingController = (device.characteristics & requiredHandTrackingCharacteristics) != requiredHandTrackingCharacteristics;

            if (isNotHeldInHandController && isNotHandTrackingController)
            {
                controllerType = null;
                return false;
            }

            // Check if the device name contains Meta/Oculus identifiers.
            var deviceName = device.name.ToLower();
            if (!(deviceName.Contains("touch") ||
                   deviceName.Contains("oculus") ||
                   deviceName.Contains("meta")))
            {
                controllerType = null;
                return false;
            }

            if (!isNotHandTrackingController)
            {
                controllerType = typeof(MetaHorizonHandTrackingController);
            }
            else
            {
                controllerType = typeof(MetaHorizonTouchController);
            }

            return true;
        }
    }
}