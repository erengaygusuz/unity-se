using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Fotbiler.UnityDesignPatterns.BuilderPattern
{
    public sealed class RobotAssemblyWorkshop : MonoBehaviour
    {
        [SerializeField]
        private Transform outputOrigin;

        [SerializeField]
        private Material chassisMaterial;

        [SerializeField]
        private Material locomotionMaterial;

        [SerializeField]
        private Material toolMaterial;

        [SerializeField]
        private Material sensorMaterial;

        [SerializeField]
        [Min(1)]
        private int maximumBuiltRobots = 6;

        private readonly List<RobotAssemblyPresenter> builtRobots =
            new List<RobotAssemblyPresenter>();

        private RobotAssemblyDirector director;

        public int BuiltRobotCount
        {
            get
            {
                RemoveDestroyedEntries();
                return builtRobots.Count;
            }
        }

        public RobotAssemblyPresenter LastBuiltRobot { get; private set; }

        public void Configure(
            Transform configuredOutputOrigin,
            Material configuredChassisMaterial,
            Material configuredLocomotionMaterial,
            Material configuredToolMaterial,
            Material configuredSensorMaterial,
            int configuredMaximumBuiltRobots = 6)
        {
            outputOrigin = configuredOutputOrigin;
            chassisMaterial = configuredChassisMaterial;
            locomotionMaterial = configuredLocomotionMaterial;
            toolMaterial = configuredToolMaterial;
            sensorMaterial = configuredSensorMaterial;
            maximumBuiltRobots = configuredMaximumBuiltRobots;
        }

        private void Start()
        {
            if (!ValidateConfiguration())
            {
                enabled = false;
                return;
            }

            director =
                new RobotAssemblyDirector(
                    new RobotBlueprintBuilder());
        }

        public bool TryBuild(
            RobotRecipe recipe,
            out RobotAssemblyPresenter presenter)
        {
            if (!Enum.IsDefined(typeof(RobotRecipe), recipe))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(recipe),
                    recipe,
                    "Unsupported robot recipe.");
            }

            presenter = null;

            if (!isActiveAndEnabled)
            {
                return false;
            }

            RemoveDestroyedEntries();

            if (builtRobots.Count >= maximumBuiltRobots)
            {
                return false;
            }

            RobotAssemblyDirector activeDirector =
                director ??
                new RobotAssemblyDirector(
                    new RobotBlueprintBuilder());

            RobotBlueprint blueprint =
                activeDirector.Construct(recipe);

            var robotObject =
                new GameObject(
                    $"Built Robot - {blueprint.DisplayName}");

            SceneManager.MoveGameObjectToScene(
                robotObject,
                gameObject.scene);

            robotObject.transform.position =
                GetOutputPosition(builtRobots.Count);

            presenter =
                robotObject.AddComponent<RobotAssemblyPresenter>();

            presenter.Configure(
                blueprint,
                chassisMaterial,
                locomotionMaterial,
                toolMaterial,
                sensorMaterial);

            builtRobots.Add(presenter);
            LastBuiltRobot = presenter;
            return true;
        }

        public void ClearBuiltRobots()
        {
            for (int i = builtRobots.Count - 1; i >= 0; i--)
            {
                RobotAssemblyPresenter presenter =
                    builtRobots[i];

                if (presenter != null)
                {
                    Destroy(presenter.gameObject);
                }
            }

            builtRobots.Clear();
            LastBuiltRobot = null;
        }

        private bool ValidateConfiguration()
        {
            if (outputOrigin == null)
            {
                Debug.LogError(
                    $"[{nameof(RobotAssemblyWorkshop)}] An output origin is required.",
                    this);

                return false;
            }

            if (maximumBuiltRobots <= 0)
            {
                Debug.LogError(
                    $"[{nameof(RobotAssemblyWorkshop)}] Maximum built robots must be greater than zero. Received: {maximumBuiltRobots}.",
                    this);

                return false;
            }

            return true;
        }

        private Vector3 GetOutputPosition(int index)
        {
            int column = index % 3;
            int row = index / 3;

            return outputOrigin.position +
                new Vector3(
                    (column - 1f) * 3.15f,
                    0f,
                    row * 3.4f);
        }

        private void RemoveDestroyedEntries()
        {
            for (int i = builtRobots.Count - 1; i >= 0; i--)
            {
                if (builtRobots[i] == null)
                {
                    builtRobots.RemoveAt(i);
                }
            }

            if (LastBuiltRobot == null &&
                builtRobots.Count > 0)
            {
                LastBuiltRobot =
                    builtRobots[builtRobots.Count - 1];
            }
        }
    }
}
