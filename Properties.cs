using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using System.Collections;
using Rewired;
using On;
using JetBrains.Annotations;

namespace CupheadModdingTemplate;

public class LoadPlayers
{
    public void Init()
    {
        On.OldManLevelOldMan.spit_cr += GlumSpit_cr;
        On.OldManLevelPuppetBall.move_cr += GlumBall_cr;
        On.OldManLevel.nextPattern_cr += GlumRNG;
        On.OldManLevelGnomeLeader.moving_cr += Ulcer;
        On.SnowCultLevelWizard.move_cr += Mortimer;
        On.SnowCultLevel.nextPattern_cr += MortimerAttack;
        On.Level.CreatePlayers += NoMug;
        On.SnowCultLevelEyeProjectile.move_cr += JackFrostMove;
        On.Level.Awake += LevelStart;
        On.AirplaneLevelBulldogPlane.catattack_cr += HowlingCat;
        On.AirplaneLevelBulldogCatAttack.cat_cr += CatAttack;
        On.AirplaneLevel.Start += TurretDog_cr;
        On.AirplaneLevelTerrier.move_in_circle_cr += MoveJetPack;
        On.AirplaneLevelLeader.fire_lasers_cr += HowlingLasers;
        On.AirplaneLevelLeader.laser_main_cr += LongerLasers;
        On.AirplaneLevelLeader.drop_shot_cr += HowlingFinal;
        On.SaltbakerLevelHeart.Update += SaltBakerHeart;
        On.SaltbakerLevelSaltbaker.turret_cr += SaltShakers;
        On.FlyingCowboyLevelCowboy.main_cr += EstherOne;
        On.FlyingCowboyLevelMeat.sausageSwitchHeight_cr += EstherPhaseThree;
        On.FlyingCowboyLevelMeat.wobble_cr += EstherFinal;
        //On.SaltbakerLevelBouncer.jump_cr += SaltBakerThree;
    }


    public void LevelStart(On.Level.orig_Awake orig, Level self)
    {
        StartedMortimer = false;
        self.StartCoroutine(Input_cr());
        orig(self);
    }

    public IEnumerator Input_cr()
    {
        for (; ;)
        {
            Globalinput = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);
            yield return null;
        }
    }


    public IEnumerator GlumSpit_cr(On.OldManLevelOldMan.orig_spit_cr orig, OldManLevelOldMan self)
    {
        AudioManager.FadeSFXVolume("sfx_dlc_omm_mouthcauldron_stirring_loop_start", 0f, 0.0001f);
        self.state = OldManLevelOldMan.State.Spit;
        self.animator.SetBool(OldManLevelOldMan.IsSpitAttackParameterID, true);
        LevelProperties.OldMan.SpitAttack p = self.properties.CurrentState.spitAttack;
        string[] spitString = p.spitString[self.spitStringMainIndex].Split(new char[]
        {
            ','
        });
        PatternString spitParryString = new PatternString(p.spitParryString, true);
        yield return self.animator.WaitForAnimationToEnd(self, "Spit_Intro_Continued", false, true);
        float height = p.spitApexHeight;
        float apexTime2 = p.spitApexTime * p.spitApexTime;
        float g = -2f * height / apexTime2;
        float viX = 2f * height / p.spitApexTime;
        float viY2 = viX * viX;
        Vector3 startPosition = self.spitRoot.transform.position;
        int ParryIndex = 0;
        for (int i=0; i < 600; i++)
        {
            Player input = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);

            if (self.endPhaseOne)
            {
                break;
            }

            if (input.GetAxis(1) < 0)
            {
                startPosition.y -= 6;
            }

            if (input.GetAxis(1) > 0)
            {
                startPosition.y += 6;
            }

            if (input.GetButtonDown(2))
            {
                if (ParryIndex < 4)
                {
                    OldManLevelSpitProjectile projectile = self.spitProjectile.Create() as OldManLevelSpitProjectile;
                    projectile.Move(startPosition, viX + 400, 50, self.spitEndArc.position.x, g, p.spitApexTime, 3);
                    yield return CupheadTime.WaitForSeconds(self, 0.3f);
                    ParryIndex += 1;
                }

                else
                {
                    OldManLevelSpitProjectile projectile = self.spitProjectilePink.Create() as OldManLevelSpitProjectile;
                    projectile.Move(startPosition, viX + 400, 50, self.spitEndArc.position.x, g, p.spitApexTime, 3);
                    yield return CupheadTime.WaitForSeconds(self, 0.3f);
                    ParryIndex = 0;
                }
                
            }

            yield return null;
        }
        self.animator.SetBool(OldManLevelOldMan.IsSpitAttackParameterID, false);
        self.spitStringMainIndex = (self.spitStringMainIndex + 1) % p.spitString.Length;
        yield return self.animator.WaitForAnimationToEnd(self, "Spit_Outro", false, true);
        float t = 0f;
        while (t < p.attackCooldown && !self.endPhaseOne)
        {
            t += CupheadTime.Delta;
            yield return null;
        }
        self.state = OldManLevelOldMan.State.Idle;
        yield return null;

    }
    public IEnumerator GlumBall_cr(On.OldManLevelPuppetBall.orig_move_cr orig, OldManLevelPuppetBall self)
    {
        float SpeedY = 0;
        self.readyToCatch = false;
        bool onGround = true;
        bool GoingDown = true;
        while (true)
        {
            Vector2 pos = self.transform.position;

            Player input = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);

            if (input.GetAxis(0) < 0)
            {
                pos.x -= 7;
            }

            if (input.GetAxis(0) > 0)
            {
                pos.x += 7;
            }

            if (GoingDown)
            {
                SpeedY += 1f;
                pos.y -= SpeedY;
                if (pos.y <= self.platformPos.y + self.size + 20f)
                {
                    pos.y = self.platformPos.y + self.size + 20f;
                    GoingDown = false;
                    onGround = true;
                }
            }

            else if(onGround)
            {
                self.animator.SetTrigger("OnBounce");
                yield return self.animator.WaitForAnimationToEnd(self, "Bounce", false, true);
                SpeedY = 35;
                onGround = false;
            }

            else
            {
                SpeedY -= 1f;
                pos.y += SpeedY;
                if (SpeedY <= 0)
                {
                    GoingDown = true;
                }
            }

            self.transform.position = pos;
            yield return null;

        }
        
    }

    public IEnumerator GlumRNG(On.OldManLevel.orig_nextPattern_cr orig, OldManLevel self)
    {
        yield return self.StartCoroutine(self.spit_cr());
    }

    public IEnumerator Ulcer(On.OldManLevelGnomeLeader.orig_moving_cr orig, OldManLevelGnomeLeader self)
    {
        YieldInstruction wait = new WaitForFixedUpdate();
        self.movingRight = MathUtils.RandomBool();
        AudioManager.Play("sfx_dlc_omm_p3_ulcer_introlaugh");
        self.animator.Play((!self.movingRight) ? "IntroRight" : "IntroLeft");
        yield return wait;
        if (!self.movingRight)
        {
            while (self.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.99f)
            {
                yield return null;
            }
            self.animator.Play("Idle");
            self.animator.Update(0f);
            self.transform.localScale = new Vector3(1f, 1f);
        }
        else
        {
            yield return self.animator.WaitForAnimationToStart(self, "Idle", false);
        }
        self.SFX_MoveLoop();
        self.StartCoroutine(self.gnome_leader_cr());
        self.timeForScreenCross = self.properties.CurrentState.gnomeLeader.bossMoveTime;
        self.locationEnd = 0f;
        AnimationHelper animHelper = self.animator.GetComponent<AnimationHelper>();
        for (; ; )
        {
            Vector2 pos = self.transform.position;

            Player input = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);

            if (input.GetAxis(0) < 0)
            {
                    pos.x -= 14;
            }

            if (input.GetAxis(0) > 0)
            {
                    pos.x += 14;
            }

            if (PauseManager.state != PauseManager.State.Paused)
            {
                float num = Mathf.Sin(Mathf.InverseLerp(self.locationStart, self.locationEnd, self.transform.position.x) * 3.14159274f);
                animHelper.Speed = 1f + num * (self.topAnimSpeed / 24f - 1f);
                self.SFXLoopVolume = 0.0001f + num * 0.3f;
                if (!self.spitting)
                {
                    AudioManager.FadeSFXVolume("sfx_dlc_omm_p3_ulcer_movement_loop", self.SFXLoopVolume, 1E-05f);
                }
            }

            self.transform.SetPosition(pos.x, pos.y, null);
            self.locationTime += CupheadTime.FixedDelta;
            yield return null;
            Plugin.Log("Loop done");

        }
    }

    public IEnumerator Mortimer(On.SnowCultLevelWizard.orig_move_cr orig, SnowCultLevelWizard self)
    {
        InBall = false;
        QuadStartDone = false;
        PeaStartDone = false;
        self.goingLeft = true;
        LevelProperties.SnowCult.Movement p = self.properties.CurrentState.movement;
        self.state = SnowCultLevelWizard.States.Idle;
        Vector3 handleRotationX = Vector3.zero;
        Vector3 handleRotationY = Vector3.zero;
        self.isMoving = true;
        for (; ; )
        {
            Vector2 pos = self.transform.position;

            Player input = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);

            if (input.GetAxis(0) < 0)//Left
            {
                if (!self.goingLeft && !QuadStartDone && !PeaStartDone)
                {
                    self.animator.SetBool("Turn", false);
                    self.animator.Play("Turn");
                    self.goingLeft = true;
                }
                if (pos.x > -640)
                {
                    pos.x -= 16;
                }
            }

            if (input.GetAxis(0) > 0)//Right
            {
                if (self.goingLeft && !QuadStartDone && !PeaStartDone)
                {
                    self.animator.SetBool("Turn", true);
                    self.animator.Play("Turn");
                    self.goingLeft = false;
                }
                if (pos.x < 640)
                {
                    pos.x += 16;
                }
            }

            self.transform.position = pos;
            yield return null;
        }
    }

    public IEnumerator MortimerAttack(On.SnowCultLevel.orig_nextPattern_cr orig, SnowCultLevel self)
    {
        yield return null;
        if (!StartedMortimer)
        {
            self.wizard.StartCoroutine(Mortack_cr(self.wizard, self));
            self.StartCoroutine(StartJackFrost(self));

        }
    }

    public IEnumerator StartJackFrost(SnowCultLevel self)
    {
        while (!self.jackFrost.gameObject.activeSelf)
        {
            yield return null;
        }
        self.jackFrost.StartCoroutine(JackFrost(self));
    }

    public IEnumerator Mortack_cr(SnowCultLevelWizard self, SnowCultLevel Parent)
    {
        StartedMortimer = true;
        QuadStartDone = false;
        PeaStartDone = false;
        SnowCultLevelQuadShot B = null;
        while (!self.dead)
        {
            Player input = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);
            if (input.GetButtonDown(2))
            {
                if (QuadStartDone)
                {
                    goto QuadShoot;
                }
                PeaStartDone = false;
                self.animator.Play("QuadshotIntro");
                yield return self.animator.WaitForAnimationToEnd(self, "QuadshotIntro");
                self.SFX_SNOWCULT_WizardQuadshotAttack();
                self.animator.Play("QuadshotContinue");
                yield return self.animator.WaitForAnimationToEnd(self, "QuadshotContinue", false, true);
                self.quadshotMask.enabled = true;
                QuadStartDone = true;
            QuadShoot:
                LevelProperties.SnowCult.QuadShot p = self.properties.CurrentState.quadShot;

                Plugin.Log("Spawning B");
                B = self.quadShotProjectile.Spawn<SnowCultLevelQuadShot>();
                B.Init(self.transform.position, new Vector2(self.transform.position.x - 10, self.transform.position.y - 50), 600, /*self.hazardDirectionString.PopString()*/ "LLL", p, 4, 0.5f, p.distanceBetween, PlayerManager.GetPlayer(PlayerId.PlayerOne));
                B.Shoot(MathUtils.DirectionToAngle(PlayerManager.GetPlayer(PlayerId.PlayerOne).transform.position));

            }

            if (input.GetButtonDown(3))
            {
                if (QuadStartDone)
                {
                    QuadStartDone = false;
                    self.animator.Play("QuadshotEnd");
                    yield return self.animator.WaitForAnimationToEnd(self, "QuadshotEnd");
                }
                self.animator.SetTrigger("StartPeashot");
                yield return self.animator.WaitForAnimationToStart(self, "Peashot_Intro", false);
                yield return null;
                PeaStartDone = true;
                self.animator.SetTrigger("OnShoot");
                while (!self.seriesShotFired)
                {
                    yield return null;
                }
                self.SFX_SNOWCULT_WizardTarotCardAttackLaunch();

            }

            if (input.GetButtonDown(4))
            {
                self.animator.Play("WhaleDrop_Intro");
                yield return CupheadTime.WaitForSeconds(self, 0.2f);
                self.animator.SetTrigger("DropWhale");
            }
            yield return null;
        }
        self.animator.SetTrigger("OnOutro");
        Parent.yeti.StartOnLeft(new Vector2(0,0));
        Parent.yeti.gameObject.SetActive(true);
        Parent.yeti.StartYeti();
        self.OnDeath();

        Plugin.Log("Past Wizard Death");
    }

    public IEnumerator JackFrost(SnowCultLevel self)
    {
        for (; ; )
        {
            Player input = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);
            if (input.GetButtonDown(5))
            {
                self.jackFrost.StartCoroutine(SplitShot(self.jackFrost));
            }
            if (input.GetButtonDown(2))
            {
                self.jackFrost.StartCoroutine(self.eye_attack_cr());
            }

            yield return null;
        }
    }

    public IEnumerator JackFrostMove(On.SnowCultLevelEyeProjectile.orig_move_cr orig, SnowCultLevelEyeProjectile self)
    {
        Plugin.Log("Started Eye");
        self.SFX_SNOWCULT_JackFrostEyeballLoop();
        //float loopSpeed = self.properties.eyeCurveSpeed;
        float pivotY = (self.startPos.y + self.endPos.y) / 2f;
        float loopSizeY = Mathf.Abs(self.startPos.y - self.endPos.y) / 2f;
        //float loopSizeX = loopSizeY;
        float pivotX = (!self.onRight) ? self.properties.distanceToTurn : (-self.properties.distanceToTurn);
        Vector3 pivot = new Vector3(pivotX, pivotY);
        //float angleToStopAt = 3.14159274f;
        if (!self.upsideDown)
        {
            Plugin.Log("Not Upside Down");
            self.transform.SetPosition(null, new float?(pivot.y - loopSizeY), null);
        }
        else
        {
            Plugin.Log("Upside Down");
            self.transform.SetPosition(null, new float?(pivot.y + loopSizeY), null);
        }
        //self.angle *= 0.0174532924f;
        //yield return self.StartCoroutine(self.move_in_cr());
        Player input = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);
        Vector2 pos = self.transform.position;
        Plugin.Log("Starting Loop");
        while (!input.GetAnyButton() || input.GetAxis(0) != 0 || input.GetAxis(1) != 0)
        {
            pos = self.transform.position;
            input = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);

            if (input.GetAxis(0) < 0)
            {
                pos.x -= 8;
            }

            if (input.GetAxis(0) > 0)
            {
                pos.x += 8;
            }

            if (input.GetAxis(1) < 0)
            {
                pos.y -= 8;
            }

            if (input.GetAxis(1) > 0)
            {
                pos.y += 8;
            }

            self.transform.position = pos;
            yield return null;
        }

        self.onRight = !self.onRight;
        self.StartCoroutine(self.move_out_cr());

    }

    public IEnumerator SplitShot(SnowCultLevelJackFrost self)
    {
        LevelProperties.SnowCult.SplitShot p = self.properties.CurrentState.splitShot;
        self.state = SnowCultLevelJackFrost.States.SplitShot;
        float posX = 0f;
        float posY = 0f;
        int timesToShoot = self.shotCoord.SubStringLength();
        self.animator.SetBool("SplitShot", true);
        yield return self.animator.WaitForAnimationToStart(self, "SplitShotStart", false);
        self.SFX_SNOWCULT_JackFrostSplitshotHandwavingStart();
        yield return self.animator.WaitForAnimationToStart(self, "SplitShotAnti", false);
        self.SFX_SNOWCULT_JackFrostSplitshotHandwavingLoop();
        while (PlayerManager.GetPlayerInput(PlayerId.PlayerTwo).GetAnyButton() == false || PlayerManager.GetPlayerInput(PlayerId.PlayerTwo).GetButtonDown(5))
        {
            Plugin.Log("Starting Input Wait Loop");
            if (PlayerManager.GetPlayerInput(PlayerId.PlayerTwo).GetButtonDown(5))
            {
                posY = self.shotCoord.PopFloat();
                posX = (float)((!self.onRight) ? 640 : -640);
                Vector3 pos = new Vector3(posX, self.transform.position.y + posY);
                Vector3 dir = pos - self.splitShotRoot.position;
                SnowCultLevelSplitShotBullet splitShot = (self.splitShotPink.PopLetter() != 'P') ? self.mouthPrefab.Spawn<SnowCultLevelSplitShotBullet>() : self.mouthPinkPrefab.Spawn<SnowCultLevelSplitShotBullet>();
                splitShot.Init(self.splitShotRoot.position, MathUtils.DirectionToAngle(dir), p.shotSpeed, p.shatterCount, p.spreadAngle, p);
                splitShot.transform.localScale = new Vector3(self.transform.parent.localScale.x, 1f);
                splitShot.main = self;
                if (splitShot)
                {
                    splitShot.Grow();
                }
                if (splitShot)
                {
                    self.animator.SetTrigger("SplitShotFire");
                    self.SFX_SNOWCULT_JackFrostSplitshotBucketLaunch();
                    while (!self.fireSplitShot)
                    {
                        yield return null;
                    }
                    self.fireSplitShot = false;
                    if (splitShot)
                    {
                        splitShot.Fire();
                    }
                }

                
            }

            yield return null;
        }
        self.animator.SetBool("SplitShot", false);
        self.SFX_SNOWCULT_JackFrostSplitshotHandwavingLoopStop();
        yield return CupheadTime.WaitForSeconds(self, p.attackDelay);
        self.state = SnowCultLevelJackFrost.States.Idle;
        yield return null;
        yield break;
    }

    public void NoMug(On.Level.orig_CreatePlayers orig, global::Level self)
    {
        self.PlayersCreated = true;
        foreach (global::AbstractPlayerController abstractPlayerController in UnityEngine.Object.FindObjectsOfType<global::AbstractPlayerController>())
        {
            UnityEngine.Object.Destroy(abstractPlayerController.gameObject);
        }
        self.players = new global::AbstractPlayerController[2];
        self.BlockChaliceCharm = new bool[2];
        self.BlockChaliceCharm[0] = self.blockChalice;
        self.BlockChaliceCharm[1] = self.blockChalice;
        bool flag = self.playerMode == PlayerMode.Custom;
        if (!flag)
        {
            bool flag2 = global::PlayerManager.Multiplayer && self.allowMultiplayer;
            if (flag2)
            {
                bool flag3 = global::PlayerData.Data.Loadouts.GetPlayerLoadout(PlayerId.PlayerOne).charm == Charm.charm_chalice && global::PlayerData.Data.Loadouts.GetPlayerLoadout(PlayerId.PlayerTwo).charm == Charm.charm_chalice;
                if (flag3)
                {
                    self.BlockChaliceCharm[(!global::Rand.Bool()) ? 1 : 0] = true;
                }
                bool isMausoleum = self.isMausoleum;
                if (isMausoleum)
                {
                    self.BlockChaliceCharm[0] = true;
                    self.BlockChaliceCharm[1] = true;
                }
                Vector3 v = (self.playerMode != PlayerMode.Plane) ? self.spawns.playerOne : self.player1PlaneSpawnPos;
                self.players[0] = global::AbstractPlayerController.Create(PlayerId.PlayerOne, v, self.playerMode);
                Vector3 v2 = new Vector2(0, 0);
                //if (self.CurrentLevel != Levels.SnowCult)
                //{
                    v2 = (self.playerMode != PlayerMode.Plane) ? self.spawns.playerTwo : self.player2PlaneSpawnPos;
                //}
                //else
                //{
                //    v2 = new Vector2(self.player2PlaneSpawnPos.x, self.player2PlaneSpawnPos.y + 1200);
                //    //goto Skip;
                //}
                PlayerMode Mode = (self.CurrentLevel == Levels.Airplane) ? PlayerMode.Plane : self.playerMode;
                self.players[1] = global::AbstractPlayerController.Create(PlayerId.PlayerTwo, v2, Mode);
                self.StartCoroutine(KILLTHEMUG(self));
            //Skip:
                //{ }
            }
            else
            {
                Vector3 v3 = (self.playerMode != PlayerMode.Plane) ? self.spawns.playerOneSingle : self.player1PlaneSpawnPos;
                self.players[0] = global::AbstractPlayerController.Create(PlayerId.PlayerOne, v3, self.playerMode);
            }
        }
    }

    public IEnumerator KILLTHEMUG(Level self)
    {
        yield return CupheadTime.WaitForSeconds(self, 5);
        AbstractPlayerController MugMan = PlayerManager.GetPlayer(PlayerId.PlayerTwo);
        MugMan.OnDeath(PlayerId.PlayerTwo);
        MugMan.stats.Health = 0;
    }

    public IEnumerator HowlingCat(On.AirplaneLevelBulldogPlane.orig_catattack_cr orig, AirplaneLevelBulldogPlane self)
    {
        LevelProperties.Airplane.Triple p = self.properties.CurrentState.triple;
        bool onLeft = self.sideString.PopLetter() == 'L';
        self.bullDogPlane.SetInteger("IdleLoopCount", 3);
        self.bullDogPlane.SetBool("InParachuteATK", true);
        self.bullDogPlane.SetBool("OnLeft", onLeft);
        yield return self.bullDogPlane.WaitForAnimationToStart(self, "Parachute_Start", false);
        self.state = AirplaneLevelBulldogPlane.State.CatAttack;
        yield return CupheadTime.WaitForSeconds(self, 0.6666667f);
        self.exitBounce = true;
        self.bounceYTimer = 1f;
        self.bullDogPlane.GetComponent<Collider2D>().enabled = false;
        yield return self.bullDogPlane.WaitForAnimationToEnd(self, "Parachute_Start", false, false);
        //yield return CupheadTime.WaitForSeconds(self, 0.35f);
        float posX = (!onLeft) ? 600f : -600f;
        Vector3 startPos = new Vector3(posX, p.yHeight);
        self.bulldogCatAttack.gameObject.SetActive(true);
        yield return null;
        self.bulldogCatAttack.StartCat(startPos);
        while (self.bulldogCatAttack.isAttacking)
        {
            yield return null;
        }
        self.bulldogCatAttack.gameObject.SetActive(false);
        self.bullDogPlane.SetBool("InParachuteATK", false);
        //yield return CupheadTime.WaitForSeconds(self, 0.125f);
        self.exitBounce = false;
        self.bounceYTimer = 1f;
        self.SFX_DOGFIGHT_BulldogPlane_ParachuteDownStop();
        yield return self.bullDogPlane.WaitForAnimationToEnd(self, "Parachute_End", false, false);
        self.bullDogPlane.GetComponent<Collider2D>().enabled = true;
        yield break;
    }

    public IEnumerator CatAttack(On.AirplaneLevelBulldogCatAttack.orig_cat_cr orig, AirplaneLevelBulldogCatAttack self)
    {
        LevelProperties.Airplane.Triple p = self.properties.CurrentState.triple;
        self.animator.Play("Intro");
        AudioManager.FadeSFXVolume("sfx_dlc_dogfight_p1_catattack_hover", 1E-05f, 1E-05f);
        AudioManager.Play("sfx_dlc_dogfight_p1_bulldog_whistle_in");
        self.emitAudioFromObject.Add("sfx_dlc_dogfight_p1_bulldog_whistle_in");
        yield return self.animator.WaitForAnimationToStart(self, "IntroLoop", false);
        yield return null;
        //yield return CupheadTime.WaitForSeconds(self, p.initialDelay);
        self.animator.SetTrigger("Continue");
        AudioManager.PlayLoop("sfx_dlc_dogfight_p1_catattack_hover");
        self.emitAudioFromObject.Add("sfx_dlc_dogfight_p1_catattack_hover");
        AudioManager.FadeSFXVolume("sfx_dlc_dogfight_p1_catattack_hover", 0.15f, 0.5f);
        AudioManager.Play("sfx_dlc_dogfight_p1_catattack_enter");
        self.emitAudioFromObject.Add("sfx_dlc_dogfight_p1_catattack_enter");
        yield return self.animator.WaitForAnimationToStart(self, "Idle", false);
        //yield return CupheadTime.WaitForSeconds(self, p.shootWarning);
        Globalinput = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);
        while (!Globalinput.GetButtonDown(5))
        {
            Globalinput = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);
            if (Globalinput.GetButtonDown(2))
            {
                self.SFX_DOGFIGHT_Cat_Shoot();
                self.animator.Play("ShootA");
                self.animator.Update(0f);
                yield return self.animator.WaitForAnimationToEnd(self, "ShootA", false, true);
            }

            if (Globalinput.GetAxis(1) < 0 && self.transform.position.y > -200)
            {
                self.transform.SetPosition(null, self.transform.position.y - 10);
            }

            if (Globalinput.GetAxis(1) > 0 && self.transform.position.y < 200)
            {
                self.transform.SetPosition(null, self.transform.position.y + 10);
            }

            yield return null;
        }
        self.animator.SetBool("Exit", true);
        AudioManager.FadeSFXVolume("sfx_dlc_dogfight_p1_catattack_hover", 0f, 0.5f);
        AudioManager.Play("sfx_dlc_dogfight_p1_catattack_leave");
        self.emitAudioFromObject.Add("sfx_dlc_dogfight_p1_catattack_leave");
        yield return self.animator.WaitForAnimationToEnd(self, "Exit", false, true);
        yield return CupheadTime.WaitForSeconds(self, p.returnDelay);
        self.isAttacking = false;
        yield break;
    }

    public void TurretDog_cr(On.AirplaneLevel.orig_Start orig, AirplaneLevel self)
    {
        self.StartCoroutine(TurretDogInput_cr(self));
        orig(self);

    }

    public IEnumerator TurretDogInput_cr(AirplaneLevel self)
    {
        while (self.bulldogPlane.gameObject.activeSelf)
        {
            Globalinput = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);

            if (Globalinput.GetAxis(0) < 0)
            {
                self.bulldogPlane.turretSpawnPoints[0].StartAttack(100, 100, 100);
            }

            if (Globalinput.GetAxis(0) > 0)
            {
                self.bulldogPlane.turretSpawnPoints[3].StartAttack(100, 100, 100);
            }

            if (Globalinput.GetAxis(1) > 0)
            {
                self.bulldogPlane.turretSpawnPoints[1].StartAttack(100, 100, 100);
            }

            if (Globalinput.GetAxis(1) < 0)
            {
                self.bulldogPlane.turretSpawnPoints[2].StartAttack(100, 100, 100);
            }

            yield return null;
        }
    }

    public IEnumerator MoveJetPack(On.AirplaneLevelTerrier.orig_move_in_circle_cr orig, AirplaneLevelTerrier self)
    {
        if (!self.index.Equals(2))
        {
            self.StartCoroutine(orig(self));
        }

        else
        {
            self.rotationOffset = Vector3.zero;
            YieldInstruction wait = new WaitForFixedUpdate();

            for (; ; )
            {
                Vector2 pos = self.transform.position;

                Globalinput = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);

                if (Globalinput.GetAxis(0) < 0)
                {
                    pos.x -= 7;
                }

                if (Globalinput.GetAxis(0) > 0)
                {
                    pos.x += 7;
                }

                if (Globalinput.GetAxis(1) > 0)
                {
                    pos.y += 7;
                }

                if (Globalinput.GetAxis(1) < 0)
                {
                    pos.y -= 7;
                }

                Vector3 lastPos = self.transform.position;
                self.transform.position = pos;

                self.flame.flipX = (Mathf.Sign(lastPos.x - self.transform.position.x) == -1f);
                if (self.angle > 6.28318548f)
                {
                    self.angle -= 6.28318548f;
                }
                if (self.angle < 0f)
                {
                    self.angle += 6.28318548f;
                }
                yield return null;
            }
        }
    }

    public IEnumerator HowlingLasers(On.AirplaneLevelLeader.orig_fire_lasers_cr orig, AirplaneLevelLeader self, List<int> lasers, List<int> lasersNext, int round)
    {
        LevelProperties.Airplane.Laser p = self.properties.CurrentState.laser;
        for (int i = 0; i < lasers.Count; i++)
        {
            if (!self.laserOut[lasers[i]])
            {
                self.laserAnimator[lasers[i]].Play("In");
            }
            self.laserOut[lasers[i]] = true;
        }
        AudioManager.Play("sfx_dlc_dogfight_p3_dogcopter_laser_buildout");
        yield return CupheadTime.WaitForSeconds(self, self.buildLaserAni.length);
        yield return CupheadTime.WaitForSeconds(self, p.laserHesitation);
        for (int j = 0; j < lasers.Count; j++)
        {
            self.laserAnimator[lasers[j]].Play("WarningStart");
        }
        AudioManager.Play("sfx_dlc_dogfight_p3_dogcopter_laser_prefire_warning");
        Transform[] OldPositions = self.laserPositions;
        int[] spin = { 0, 0, 0, 0, 0 };
        for (int i = 0; i < 150; i++)
        {
            Globalinput = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);
            Vector2 LaserPos;

            if (Globalinput.GetAxis(1) < 0)
            {
                for (int j = 0; j < 6; j++)
                {
                    switch (j)
                    {
                        case 0: { LaserPos = new Vector2(168 - 640, 540 - 360); break; }
                        case 1: { LaserPos = new Vector2(190 - 640, 0); break; }
                        case 2: { LaserPos = new Vector2(460, 173); break; }
                        case 3: { LaserPos = new Vector2(433, 20); break; }
                        default: { LaserPos = new Vector2(475, -130); break; }
                    }


                    if (lasers.Contains(j))
                    {
                        if (!(j == 0 || j == 1))
                        {
                            self.laserPositions[j].RotateAround(LaserPos, new Vector3(0, 0, 1), 2);
                            spin[j] += 2;
                        }

                        else
                        {
                            self.laserPositions[j].RotateAround(LaserPos, new Vector3(0, 0, 1), 358);
                            spin[j] -= 2;
                        }
                    }

                    else
                    {
                        string J = j.ToString();
                        Plugin.Log("Doesn't contain j!" + J);
                    }
                }



                }

            if (Globalinput.GetAxis(1) > 0)
            {
                for (int j = 0; j < 6; j++)
                {
                    switch (j)
                    {
                        case 0: { LaserPos = new Vector2(168 - 640, 540 - 360); break; }
                        case 1: { LaserPos = new Vector2(190 - 640, 0); break; }
                        case 2: { LaserPos = new Vector2(460, 173); break; }
                        case 3: { LaserPos = new Vector2(433, 20); break; }
                        default: { LaserPos = new Vector2(475, -130); break; }
                    }

                    if (lasers.Contains(j))
                    {
                        if (!(j == 0 || j == 1))
                        {
                            self.laserPositions[j].RotateAround(LaserPos, new Vector3(0, 0, 1), 358);
                            spin[j] -= 2;
                        }

                        else
                        {
                            self.laserPositions[j].RotateAround(LaserPos, new Vector3(0, 0, 1), 2);
                            spin[j] += 2;
                        }
                    }

                    else
                    {
                        string J = j.ToString();
                        Plugin.Log("Doesn't contain j!" + J);
                    }
                }
            }

            yield return null;
        }
        for (int k = 0; k < lasers.Count; k++)
        {
            self.laserAnimator[lasers[k]].Play("FireStart");
        }
        AudioManager.Play("sfx_dlc_dogfight_p3_dogcopter_laser_fire");
        yield return CupheadTime.WaitForSeconds(self, p.laserDuration);

        for (int i = 0; i < 5; i++)
        {
            Vector2 LaserPos;
            switch (i)
            {
                case 0: { LaserPos = new Vector2(168 - 640, 540 - 360); break; }
                case 1: { LaserPos = new Vector2(190 - 640, 0); break; }
                case 2: { LaserPos = new Vector2(460, 173); break; }
                case 3: { LaserPos = new Vector2(433, 20); break; }
                default: { LaserPos = new Vector2(475, -130); break; }
            }
            self.laserPositions[i].RotateAround(LaserPos, new Vector3(0, 0, 1), 360-spin[i]);
        }

        bool puttingAtLeastOneLaserAway = false;
        for (int l = 0; l < lasers.Count; l++)
        {
            self.laserOut[lasers[l]] = (lasersNext.Contains(lasers[l]) && !p.forceHide);
            self.laserAnimator[lasers[l]].SetBool("StayOut", self.laserOut[lasers[l]]);
            self.laserAnimator[lasers[l]].Play("End");
            if (!self.laserOut[lasers[l]])
            {
                puttingAtLeastOneLaserAway = true;
            }
        }
        if (puttingAtLeastOneLaserAway)
        {
            AudioManager.Play("sfx_dlc_dogfight_p3_dogcopter_laser_unbuild");
        }

        yield break;
    }

    public IEnumerator LongerLasers(On.AirplaneLevelLeader.orig_laser_main_cr orig, AirplaneLevelLeader self)
    {
        self.IsAttacking = true;
        LevelProperties.Airplane.Laser p = self.properties.CurrentState.laser;
        string[] laserPositionStrings = p.laserPositionStrings[self.laserPositionStringsMainIndex].Split(new char[]
        {
            ','
        });
        for (int i = 0; i < laserPositionStrings.Length; i++)
        {
            string[] lasers = laserPositionStrings[i].Split(new char[]
            {
                ':'
            });
            self.lasersToShoot = self.GetLasersToShoot(lasers);
            if (i + 1 < laserPositionStrings.Length)
            {
                string[] lasers2 = laserPositionStrings[i + 1].Split(new char[]
                {
                    ':'
                });
                self.lasersNextToShoot = self.GetLasersToShoot(lasers2);
            }
            else
            {
                self.lasersNextToShoot = new List<int>();
            }
            self.StartCoroutine(self.fire_lasers_cr(self.lasersToShoot, self.lasersNextToShoot, i));
            yield return CupheadTime.WaitForSeconds(self, self.buildLaserAni.length + p.laserHesitation + p.warningTime + p.laserDuration + p.laserDelay + 3);
        }
        yield return CupheadTime.WaitForSeconds(self, self.buildLaserAni.length);
        self.laserPositionStringsMainIndex = (self.laserPositionStringsMainIndex + 1) % p.laserPositionStrings.Length;
        self.IsAttacking = false;
        yield return null;
        yield break;
    }

    public IEnumerator HowlingFinal(On.AirplaneLevelLeader.orig_drop_shot_cr orig, AirplaneLevelLeader self)
    {
        self.IsAttacking = true;
        LevelProperties.Airplane.Dropshot p = self.properties.CurrentState.dropshot;
        self.bulletDelayString.SetSubStringIndex(0);
        AirplaneLevelDropBullet[] bullets = new AirplaneLevelDropBullet[self.bulletDelayString.SubStringLength()];
        bool onLeft = true;
        AudioManager.PlayLoop("sfx_dlc_dogfight_p3_leader_buttonpresses_loop");
        for (int i = 0; i < 200; i++)
        {
            if (Globalinput.GetAxis(0) != 0)
            {
                onLeft = (Globalinput.GetAxis(0) < 0) ? true : false;
                bool isRed = Rand.Bool();
                AirplaneLevelDropBullet bullet = (!isRed) ? self.yellowBullet : self.redBullet;
                Vector3 pos = Vector3.zero;
                pos.x = ((!onLeft) ? 380f : -380f);
                pos.y = ((!isRed) ? self.yellowPosSideways.position.y : self.redPosSideways.position.y);
                Transform startPos = (!onLeft) ? self.rightDogBowlSpawn : self.leftDogBowlSpawn;
                AirplaneLevelDropBullet b = bullet.Spawn<AirplaneLevelDropBullet>();
                b.Init(pos, startPos.position, p.bulletDropSpeed, p.bulletShootSpeed, onLeft, self.camRotatedHorizontally);
                bullets[2] = b;
                AudioManager.Play("sfx_dlc_dogfight_p3_dogcopter_dogbowl_fire");
                Transform flashPos = (!onLeft) ? self.flashRootRight : self.flashRootLeft;
                Effect flash = self.flashEffect.Create(flashPos.position, flashPos.localScale);
                flash.transform.rotation = flashPos.rotation;

                while (Globalinput.GetAxis(0) != 0)
                {
                    yield return null;
                }
            }
            yield return null;
        }
        self.animator.SetTrigger("EndButtonPush");
        AudioManager.FadeSFXVolume("sfx_dlc_dogfight_p3_leader_buttonpresses_loop", 0f, 0.25f);
        bool stillAttacking = true;
        while (stillAttacking)
        {
            bool bulletsAlive = false;
            foreach (AirplaneLevelDropBullet airplaneLevelDropBullet in bullets)
            {
                if (airplaneLevelDropBullet.isMoving)
                {
                    bulletsAlive = true;
                }
            }
            if (!bulletsAlive)
            {
                stillAttacking = false;
                break;
            }
            yield return null;
        }
        self.IsAttacking = false;
        yield return null;
        yield break;
    }

    public IEnumerator EstherOne(On.FlyingCowboyLevelCowboy.orig_main_cr orig, FlyingCowboyLevelCowboy self)
    {
        self.StartCoroutine(self.spawnBirdEnemies_cr());
        int i = 0;
        for (; ; )
        {
            while (self.phase2Trigger)
            {
                yield return null;
            }

            if (Globalinput.GetAxis(1) != 0)
            {
                self.state = FlyingCowboyLevelCowboy.State.Wait;
                LevelProperties.FlyingCowboy.Cart p = self.properties.CurrentState.cart;
                self.animator.SetBool("OnHide", true);
                string animationselfName = (!self.onBottom) ? "HideToLow" : "HideToHigh";
                //yield return self.animator.WaitForNormalizedTime(self, 1f, animationselfName + "Start", 0, false, false, true);
                self.animator.Play((!self.onBottom) ? "ToOpen" : "ToClosed", FlyingCowboyLevelCowboy.DoorsAnimatorLayer);
                //yield return CupheadTime.WaitForSeconds(self, p.cartPopinTime);
                self.onBottom = !self.onBottom;
                self.animator.SetBool("IsLow", self.onBottom);
                yield return self.animator.WaitForAnimationToStart(self, animationselfName + "End", false);
                self.animator.SetBool("OnHide", false);
                yield return self.animator.WaitForAnimationToEnd(self, animationselfName + "End", false, true);
                self.state = FlyingCowboyLevelCowboy.State.Idle;
            }

            if (Globalinput.GetButtonDown(2))
            {
                LevelProperties.FlyingCowboy.BeamAttack p = self.properties.CurrentState.beamAttack;
                self.state = FlyingCowboyLevelCowboy.State.BeamAttack;
                self.cactus.SetActive(true);
                string prefix = (!self.onBottom) ? "Cactus_High." : "Cactus_Low.";
                self.animator.SetTrigger("OnCactus");
                yield return self.animator.WaitForAnimationToEnd(self, prefix + "Intro", false, true);
                //yield return CupheadTime.WaitForSeconds(self, p.beamWarningTime);
                self.animator.SetTrigger("EndLasso");
                self.SFX_COWGIRL_COWGIRL_LassoSpinLoopStop();
                yield return self.animator.WaitForAnimationToStart(self, prefix + "Hold", false);
                yield return CupheadTime.WaitForSeconds(self, p.beamDuration);
                self.animator.SetTrigger("EndCactusHold");
                yield return self.animator.WaitForAnimationToEnd(self, prefix + "End", false, true);
                self.cactus.SetActive(false);
                yield return self.StartCoroutine(self.breakableRecoveryPhase1_cr(p.attackRecovery));
                self.state = FlyingCowboyLevelCowboy.State.Idle;
            }

            if (Globalinput.GetButtonDown(5)) // SHOOTS TWO THEN GETS STUCK! OOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOO
            {
                LevelProperties.FlyingCowboy.SnakeAttack p = self.properties.CurrentState.snakeAttack;
                self.state = FlyingCowboyLevelCowboy.State.SnakeAttack;
                string animationPrefix = "SnakeOil" + ((!self.onBottom) ? "_High" : "_Low") + ".";
                self.animator.SetTrigger("OnSnakeOil");
                self.animator.SetBool("SnakeInitialDelay", false);
                int shotsPerAttack = self.snakeOilShotsPerAttackString.PopInt();
                while (!Globalinput.GetAnyButton() || Globalinput.GetButtonDown(5))
                {
                    if (self.phase2Trigger)
                    {
                        break;
                    }
                    if (Globalinput.GetButtonDown(5))
                    {
                        yield return self.animator.WaitForAnimationToEnd(self, animationPrefix + "SnakeOilShoot", false, true);
                        //yield return CupheadTime.WaitForSeconds(self, p.attackDelay);
                        self.animator.SetTrigger("OnSnakeShoot");
                        yield return self.animator.WaitForAnimationToStart(self, animationPrefix + "SnakeOilShoot", false);
                    }
                    yield return null;
                    
                }
                self.animator.SetTrigger("OnSnakeEnd");
                yield return self.animator.WaitForAnimationToEnd(self, animationPrefix + "SnakeOilExit", false, true);
                yield return self.StartCoroutine(self.breakableRecoveryPhase1_cr(p.attackRecovery));
                self.state = FlyingCowboyLevelCowboy.State.Idle;
            }

            i = (i < 100) ? i + 1 : 0;
            if (i == 0)
            {
                self.StartCoroutine(self.spawnBackshotEnemy_cr());
            }
            yield return null;

        }
    }

    public IEnumerator EstherPhaseThree(On.FlyingCowboyLevelMeat.orig_sausageSwitchHeight_cr orig, FlyingCowboyLevelMeat self)
    {
        self.animator.SetBool("IsFlying", true);
        AudioManager.Stop("sfx_dlc_cowgirl_p3_sausage_footstep_loop");
        string transitionAnimation = "Sg_Run_To_Fly";
        yield return self.animator.WaitForAnimationToEnd(self, transitionAnimation, false, true);
        self.isFlying = true;

        for (; ; )
        {
            Globalinput = PlayerManager.GetPlayerInput(PlayerId.PlayerTwo);
            if (Globalinput.GetAxis(1) != 0)
            {
                Vector2 pos = self.transform.position;
                Vector2 DesiredPosition = (Globalinput.GetAxis(1) < 0) ? new Vector2(pos.x, pos.y - 10) : new Vector2(pos.x, pos.y + 10);
                self.transform.SetPosition(DesiredPosition.x, DesiredPosition.y);
            }
            yield return null;
        }
    }

    public IEnumerator EstherFinal(On.FlyingCowboyLevelMeat.orig_wobble_cr orig, FlyingCowboyLevelMeat self, object transform, object wobbleRadius, object wobbleDuration, object initialPosition, FlyingCowboyLevelMeat.MeatPhase phase, bool useLocal, bool easeWobble)
    { 
        for(; ; )
        {
            if (Globalinput.GetAxis(1) != 0)
            {
                Vector2 pos = self.transform.position;
                Vector2 DesiredPosition = (Globalinput.GetAxis(1) < 0) ? new Vector2(pos.x, pos.y - 3) : new Vector2(pos.x, pos.y + 3);
                self.transform.SetPosition(DesiredPosition.x, DesiredPosition.y);
            }
            yield return null;
        }
    }

    public void SaltBakerHeart(On.SaltbakerLevelHeart.orig_Update orig, SaltbakerLevelHeart self)
    {
        Vector2 pos = self.transform.position;
        orig(self);
        if (self.damageDealer != null)
        {
            self.damageDealer.Update();
        }
        if (self.isMoving)
        {

            if (Globalinput.GetAxis(0) != 0)
            {
                pos.x += (Globalinput.GetAxis(0) < 0) ? -6 : 6;
            }

            if (Globalinput.GetAxis(1) != 0)
            {
                pos.y += (Globalinput.GetAxis(1) < 0) ? -6 : 6;
            }

            self.transform.SetPosition(pos.x, pos.y);
        }
        self.CheckBounds();
        if (!self.isDead)
        {
            self.pinkSprite.enabled = self.CanParry;
        }
        if (self.CanParry && !self.isDead)
        {
            self.pinkSprite.color = new Color(self.pinkSprite.color.r, self.pinkSprite.color.g, self.pinkSprite.color.b, self.pinkSprite.color.a + Time.deltaTime * 2f);
            self.regularSprite.color = new Color(self.regularSprite.color.r, self.regularSprite.color.g, self.regularSprite.color.b, self.regularSprite.color.a - Time.deltaTime * 0.5f);
        }
    }

    public IEnumerator SaltShakers(On.SaltbakerLevelSaltbaker.orig_turret_cr orig, SaltbakerLevelSaltbaker self)
    {
        Plugin.Log("Works as intended");
        LevelProperties.Saltbaker.Turrets p = self.properties.CurrentState.turrets;
        self.turretFiringDir = Rand.PosOrNeg();
        PatternString bulletTypeString = new PatternString(p.bulletTypeString, true, true);
        int Index = 0;
        for (; ; )
        {
            if (Globalinput.GetAxis(0) != 0 || Globalinput.GetAxis(1) != 0)
            {
                if (Globalinput.GetAxis(0) != 0)
                {
                    Index = (Globalinput.GetAxis(0) < 0) ? 0 : 1;
                }

                else if (Globalinput.GetAxis(1) != 0)
                {
                    Index = (Globalinput.GetAxis(1) < 0) ? 2 : 3;
                }
                bool isPink = bulletTypeString.PopLetter() == 'P';
                if (self.turrets[Index].IsActivated)
                {
                    self.turrets[Index].Shoot(isPink, p.warningTime);
                }
            }
            yield return null;
        }
    }

    //public IEnumerator SaltBakerThree(On.SaltbakerLevelBouncer.orig_jump_cr orig, SaltbakerLevelBouncer self)
    //{
    //    Plugin.Log("Hook Works");
        //LevelProperties.Saltbaker.Bouncer p = self.properties.CurrentState.bouncer;
        //AnimationHelper animHelper = self.GetComponent<AnimationHelper>();
        //while (!self.isDead)
        //{
        //    yield return self.animator.WaitForAnimationToEnd(self, "Explode", false, false);
        //    self.transform.position = self.bouncerStartPos;
        //    self.animator.Play("Idle");
        //    self.saltHands.Play();
        //    foreach (Collider2D collider2D in self.colliders)
        //    {
        //        collider2D.enabled = false;
        //    }
        //    yield return CupheadTime.WaitForSeconds(self, 3.5f);
        //    self.SFX_SALTB_Bouncer_Twirl();
        //    YieldInstruction wait = new WaitForFixedUpdate();
        //    foreach (Collider2D collider2D2 in self.colliders)
        //    {
        //        collider2D2.enabled = true;
        //    }
        //    bool goingRight = Rand.Bool();
        //    float velocityY = 0f;
        //    float velocityX = 0f;
        //    float gravity = p.initDropYGravity;
        //    self.onGroundY = (float)Level.Current.Ground + self.GetComponent<Collider2D>().bounds.size.y / 2f + 13f;
        //    float maxX = (float)Level.Current.Right - self.GetComponent<Collider2D>().bounds.size.x / 2f;
        //    self.minShadowHeight = self.onGroundY + 75f - p.jumpGravity * 0.027777778f + p.jumpYSpeed * 0.166666672f;
        //    self.maxShadowHeight = self.onGroundY + p.jumpYSpeed * p.jumpYSpeed / (p.jumpGravity * 2f);
        //    AbstractPlayerController player = PlayerManager.GetNext();
        //    self.transform.SetPosition(new float?(player.transform.position.x), null, null);
        //    float timeToGround = self.TimeToGround(velocityY, self.onGroundY + 75f, gravity);
        //    float animTimeOnLand = -1f;
        //    bool useLandB = false;
        //    for (int i = 0; i < p.numBounces + 1; i++)
        //    {
        //        while (self.transform.position.y > self.onGroundY + 75f)
        //        {
        //            timeToGround -= CupheadTime.FixedDelta;
        //            if (animTimeOnLand < 0f && self.animator.GetCurrentAnimatorStateInfo(0).fullPathHash == self.idleHash)
        //            {
        //                float num = (timeToGround - 0.1f) / 0.6666667f;
        //                animTimeOnLand = (num + self.animator.GetCurrentAnimatorStateInfo(0).normalizedTime) % 1f;
        //                float num2 = Mathf.Min(Mathf.Abs(animTimeOnLand - 0.84375f), Mathf.Abs(0.84375f - animTimeOnLand));
        //                float num3 = Mathf.Min(Mathf.Abs(animTimeOnLand - 0.40625f), Mathf.Abs(0.40625f - animTimeOnLand));
        //                useLandB = (num2 > num3 && i < p.numBounces);
        //                float num4 = animTimeOnLand - ((!useLandB) ? 0.84375f : 0.40625f);
        //                float num5 = num - num4;
        //                animHelper.Speed = num5 / num;
        //            }
        //            if (timeToGround < 0.1f)
        //            {
        //                animHelper.Speed = 1f;
        //                if (i == p.numBounces || self.isDead)
        //                {
        //                    self.animator.Play("Explode");
        //                }
        //                else
        //                {
        //                    self.animator.Play((!useLandB) ? "Land_A" : "Land_B");
        //                }
        //            }
        //            velocityY -= gravity * CupheadTime.FixedDelta;
        //            if (i > 0)
        //            {
        //                velocityX = ((!goingRight) ? (-p.jumpXSpeed) : p.jumpXSpeed);
        //            }
        //            float MyDeltaX = 0f;
        //            if (Globalinput.GetAxis(0) != 0)
        //            {
        //                MyDeltaX = (Globalinput.GetAxis(1) < 0) ? -10 : 10;
        //            }

        //            self.transform.AddPosition(MyDeltaX, velocityY * CupheadTime.FixedDelta, 0f);

        //            yield return wait;
        //        }
        //        CupheadLevelCamera.Current.Shake(30f, 0.7f, false);
        //        self.transform.SetPosition(new float?(self.transform.position.x + velocityX / Mathf.Abs(velocityY) * 75f), new float?(self.onGroundY), null);
        //        self.landFXAnimator.transform.position = self.transform.position;
        //        self.landFXAnimator.Play("LandFX");
        //        while (self.animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.55f && !self.isDead)
        //        {
        //            yield return null;
        //        }
        //        if (i < p.numBounces && !self.isDead)
        //        {
        //            velocityY = p.jumpYSpeed;
        //            velocityX = ((!goingRight) ? (-p.jumpXSpeed) : p.jumpXSpeed);
        //            gravity = p.jumpGravity;
        //            self.transform.position += Vector3.up * 76f;
        //            self.transform.position += Vector3.right * (velocityX / Mathf.Abs(velocityY) * 75f);
        //            timeToGround = self.TimeToGround(velocityY, self.onGroundY + 75f, gravity);
        //            animTimeOnLand = -1f;
        //        }
        //        if (self.isDead)
        //        {
        //            break;
        //        }
        //        yield return wait;
        //    }
        //    foreach (Collider2D collider2D3 in self.colliders)
        //    {
        //        collider2D3.enabled = false;
        //    }
        //    if (self.isDead && !self.animator.GetCurrentAnimatorStateInfo(0).IsName("Explode"))
        //    {
        //        self.animator.Play("Explode", 0, 0f);
        //        self.animator.Update(0f);
        //    }
        //}
    //}
   


    Player Globalinput;
    bool InAir = false;
    bool InBall = false;    
    bool QuadStartDone = false;
    bool PeaStartDone = false;
    bool StartedMortimer = false;
}


    