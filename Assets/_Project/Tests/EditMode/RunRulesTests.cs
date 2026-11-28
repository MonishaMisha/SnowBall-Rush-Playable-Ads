using NUnit.Framework;
using UnityEngine;

namespace SnowballRush.Tests
{
    public class RunRulesTests
    {
        sealed class FakeBall : IRunBall
        {
            public float Grown;
            public float Damage;
            public int Hits;

            public void Grow(float amount) => Grown += amount;

            public void TakeHit(float amount)
            {
                Damage += amount;
                Hits++;
            }
        }

        GameSettings _settings;
        GameEvents _events;
        FakeBall _ball;
        RunRules _rules;

        [SetUp]
        public void SetUp()
        {
            // Default field values: HitGracePeriod 0.6, AttemptTimeLimit 35.
            _settings = ScriptableObject.CreateInstance<GameSettings>();
            _events = new GameEvents();
            _ball = new FakeBall();
            _rules = new RunRules(_ball, _settings, _events);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_settings);

        [Test]
        public void AddGems_AccumulatesAndReportsTotal()
        {
            int reported = -1;
            _events.GemsChanged += total => reported = total;

            _rules.AddGems(1);
            _rules.AddGems(2);

            Assert.AreEqual(3, _rules.Gems);
            Assert.AreEqual(3, reported);
        }

        [Test]
        public void Combo_CountsUp_AndExpiresAfterWindow()
        {
            _rules.AddCombo();
            _rules.AddCombo();
            Assert.AreEqual(3, _rules.AddCombo());

            _rules.Tick(RunRules.ComboWindow - 0.05f);
            Assert.AreEqual(3, _rules.Combo, "Still inside the window");

            _rules.Tick(0.1f);
            Assert.AreEqual(0, _rules.Combo);
        }

        [Test]
        public void TryDamage_SecondHitInsideGracePeriod_IsFree()
        {
            Assert.IsTrue(_rules.TryDamage(0.25f));
            _rules.Tick(_settings.HitGracePeriod * 0.5f);
            Assert.IsFalse(_rules.TryDamage(0.25f));

            Assert.AreEqual(1, _ball.Hits);
            Assert.AreEqual(0.25f, _ball.Damage, 1e-5f);
        }

        [Test]
        public void TryDamage_AfterGracePeriod_HurtsAgain()
        {
            _rules.TryDamage(0.25f);
            _rules.Tick(_settings.HitGracePeriod + 0.01f);

            Assert.IsTrue(_rules.TryDamage(0.25f));
            Assert.AreEqual(2, _ball.Hits);
        }

        [Test]
        public void TryDamage_EndsCombo()
        {
            _rules.AddCombo();
            _rules.AddCombo();

            _rules.TryDamage(0.25f);

            Assert.AreEqual(0, _rules.Combo);
        }

        [Test]
        public void Grow_IsPassedToTheBall()
        {
            _rules.Grow(0.08f);
            Assert.AreEqual(0.08f, _ball.Grown, 1e-5f);
        }

        [Test]
        public void IsOutOfTime_OnlyAfterTheLimit()
        {
            _rules.Tick(_settings.AttemptTimeLimit);
            Assert.IsFalse(_rules.IsOutOfTime, "Exactly at the limit still counts as in time");

            _rules.Tick(0.01f);
            Assert.IsTrue(_rules.IsOutOfTime);
        }

        [Test]
        public void Reset_ClearsTheAttempt()
        {
            _rules.AddGems(4);
            _rules.AddCombo();
            _rules.TryDamage(0.25f);
            _rules.Tick(10f);

            _rules.Reset();

            Assert.AreEqual(0, _rules.Gems);
            Assert.AreEqual(0, _rules.Combo);
            Assert.AreEqual(0f, _rules.RunTime);
            Assert.IsTrue(_rules.TryDamage(0.25f), "Grace period is cleared too");
        }
    }
}
