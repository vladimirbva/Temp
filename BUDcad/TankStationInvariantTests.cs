#if TESTS
using System;
using System.Linq;
using TechScheme;
using Xunit;
namespace TechScheme.Tests
{
    public class TankStationInvariantTests
    {
        private static int WaterIdx()
        {
            if (ComponentLibrary.Items.Count == 0) ComponentLibrary.Load();
            for (int i = 0; i < ComponentLibrary.MaxComponents; i++)
                if (string.Equals(ComponentLibrary.NameAt(i), "Вода", StringComparison.OrdinalIgnoreCase)) return i;
            return 0;
        }
        private static (System.Collections.Generic.List<SceneObject>, System.Collections.Generic.List<SceneConnection>) DimaScene()
        {
            int iw = WaterIdx();
            var kt24 = new SceneObject { Kind = ObjectKind.TerminalPoint, Name = "КТ-24", Pressure = 2.0, Temperature = 20 };
            kt24.Composition[iw] = 100; // вода 100%
            var pump = new SceneObject { Kind = ObjectKind.Pump, Name = "Насос-1", PumpMaxFlow = 104, PumpMaxDp = 4.0, PumpRunning = true };
            var tank = new SceneObject { Kind = ObjectKind.Tank, Name = "Емкость-1", VesselDiameter = 1.5, VesselLength = 3.75, LiquidLevel = 0.502, GasPressure = 0.05 }; // ПОДУШКА низкая — корневое условие Г1
            // фактические высоты уточняются владельцем
            tank.Nozzles.Add(new Nozzle { Name = "верх", Role = NozzleRole.Generic, HeightFrac = 0.95 });
            tank.Nozzles.Add(new Nozzle { Name = "сред", Role = NozzleRole.Generic, HeightFrac = 0.5 });
            tank.Nozzles.Add(new Nozzle { Name = "низ", Role = NozzleRole.Generic, HeightFrac = 0.05 });
            var kt25 = new SceneObject { Kind = ObjectKind.TerminalPoint, Name = "КТ-25", Pressure = 1.0, Temperature = 20 };
            foreach (var o in new[] { kt24, pump, kt25 }) o.EnsureDefaultNozzles();
            var conns = new System.Collections.Generic.List<SceneConnection>
            {
                new SceneConnection { Name = "Труба-95", FromId = kt24.Id, ToId = pump.Id, FromNozzleId = kt24.Nozzles[0].Id, ToNozzleId = pump.Nozzles.First(n=>n.Role==NozzleRole.PumpIn).Id, Diameter = 0.1, Length = 10 },
                new SceneConnection { Name = "Труба-97", FromId = pump.Id, ToId = tank.Id, FromNozzleId = pump.Nozzles.First(n=>n.Role==NozzleRole.PumpOut).Id, ToNozzleId = tank.Nozzles[1].Id, Diameter = 0.1, Length = 10 },
                new SceneConnection { Name = "Труба-96", FromId = tank.Id, ToId = kt25.Id, FromNozzleId = tank.Nozzles[2].Id, ToNozzleId = kt25.Nozzles[0].Id, Diameter = 0.1, Length = 10 },
            };
            return (new System.Collections.Generic.List<SceneObject> { kt24, pump, tank, kt25 }, conns);
        }
        [Fact]
        public void Static_TankSumQ_Zero_NoClamp_PhysicalVelocity()
        {
            var (objs, conns) = DimaScene();
            var st = new HydraulicSettings { SimMode = false, DynamicCapacity = false };
            var r = HydraulicEngine.Calculate(objs, conns, st);
            var tank = objs.First(o => o.Name == "Емкость-1");
            double sumQ = 0;
            foreach (var n in r.Nodes.Where(n => n.ObjId == tank.Id))
                foreach (var e in r.Edges) { double qh = e.Q*3600; if (e.NodeBKey == n.Key) sumQ += qh; else if (e.NodeAKey == n.Key) sumQ -= qh; }
            Assert.True(Math.Abs(sumQ) < 1.0, $"ΣQ штуцеров={sumQ:0.#} (6.1)");
            Assert.DoesNotContain(r.Warnings, w => w.Contains("клампирован"));
            Assert.True(r.Edges.All(e => Math.Abs(e.Q*3600) <= st.QClampM3h + 1e-6), "6.3");
            Assert.True(r.Edges.All(e => Math.Abs(e.Q)*4/(Math.PI*Math.Pow(Math.Max(1e-9,e.Diameter),2)) <= st.MaxPipeVelocityMs + 1e-6), "6.4");
        }
        [Fact]
        public void Dynamic_TankNoAnom_PhysImbalanceSmall()
        {
            var (objs, conns) = DimaScene();
            var state = new SimulationState();
            var st = new HydraulicSettings { SimMode = true, DynamicCapacity = true };
            HydraulicResult r = null;
            for (int t = 0; t < 10; t++) r = HydraulicEngine.SimulateTick(objs, conns, st, state, 1.0);
            Assert.True(r.MaxImbalanceRel < 0.1, $"ImbalanceRelPhys={r.MaxImbalanceRel:0.###} (6.2)");
            Assert.DoesNotContain(r.Warnings, w => w.Contains("ANOM"));
        }
    }
}
#endif
