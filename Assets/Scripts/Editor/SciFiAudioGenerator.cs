#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GravitySwitch.EditorTools
{
    /// <summary>
    /// Procedurally synthesizes original instrumental sci-fi background music tracks, musical cues,
    /// environmental ambience loops, and futuristic sound effects as 16-bit 44.1kHz mono WAV files,
    /// saving directly to Assets/Audio/Music/, Assets/Audio/Ambience/, and Assets/Audio/SFX/.
    /// </summary>
    public static class SciFiAudioGenerator
    {
        private const int SampleRate = 44100;

        [MenuItem("GravitySwitch/Audio/Generate All Sci-Fi Audio", priority = 11)]
        public static void GenerateAllAudio()
        {
            EnsureDirectories();

            // 1. Background Music & Musical Cues (60-second multi-section seamless looping tracks + cues)
            GenerateMusicMainMenu("Assets/Audio/Music/music_main_menu.wav", 60.0f);
            GenerateMusicTraining("Assets/Audio/Music/music_sector01_training.wav", 60.0f);
            GenerateMusicReactor("Assets/Audio/Music/music_sector02_reactor.wav", 60.0f);
            GenerateMusicPowerGrid("Assets/Audio/Music/music_sector03_powergrid.wav", 60.0f);
            GenerateMusicQuantumCore("Assets/Audio/Music/music_sector04_quantum.wav", 60.0f);
            GenerateMusicEscapeBay("Assets/Audio/Music/music_sector05_escapebay.wav", 60.0f);
            GenerateCueMissionComplete("Assets/Audio/Music/music_mission_complete.wav");
            GenerateCueGameOver("Assets/Audio/Music/music_game_over.wav");

            // Legacy fallback track for backward compatibility
            GenerateAmbientHum("Assets/Audio/Music/ambient_space_hum.wav", 4.0f);

            // 2. Seamless Environmental Ambience Loops (4 Tracks)
            GenerateAmbienceMachinery("Assets/Audio/Ambience/sfx_ambience_machinery.wav", 4.0f);
            GenerateAmbienceReactor("Assets/Audio/Ambience/sfx_ambience_reactor.wav", 4.0f);
            GenerateAmbienceGenerator("Assets/Audio/Ambience/sfx_ambience_generator.wav", 4.0f);
            GenerateAmbienceAlarm("Assets/Audio/Ambience/sfx_ambience_alarm.wav", 4.0f);

            // 3. Original Sound Effects (14 SFX Clips)
            GenerateUIHover("Assets/Audio/SFX/sfx_ui_hover.wav");
            GenerateUIClick("Assets/Audio/SFX/sfx_ui_click.wav");
            GenerateUIDenied("Assets/Audio/SFX/sfx_ui_denied.wav");
            GenerateMenuTransition("Assets/Audio/SFX/sfx_menu_transition.wav");
            GenerateFootstep("Assets/Audio/SFX/sfx_footstep.wav");
            GenerateJump("Assets/Audio/SFX/sfx_jump.wav");
            GenerateLand("Assets/Audio/SFX/sfx_land.wav");
            GenerateGravitySwitch("Assets/Audio/SFX/sfx_gravity_switch.wav");
            GenerateGravityReady("Assets/Audio/SFX/sfx_gravity_ready.wav");
            GenerateHazardZap("Assets/Audio/SFX/sfx_hazard_zap.wav");
            GenerateDoorAirlock("Assets/Audio/SFX/sfx_door_airlock.wav");
            GenerateCheckpointChime("Assets/Audio/SFX/sfx_checkpoint.wav");
            GeneratePlayerDeath("Assets/Audio/SFX/sfx_player_death.wav");
            GenerateMissionCompleteSfx("Assets/Audio/SFX/sfx_mission_complete.wav");

            AssetDatabase.Refresh();
            Debug.Log("[SciFiAudioGenerator] Successfully generated 8 music tracks, 4 ambience loops, and 14 sci-fi sound effects.");
        }

        private static void EnsureDirectories()
        {
            EnsureDir("Assets/Audio/Music");
            EnsureDir("Assets/Audio/Ambience");
            EnsureDir("Assets/Audio/SFX");
        }

        private static void EnsureDir(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        // ================= DSP WAVEFORM HELPERS =================

        private static float SoftSaw(float phase, int harmonics = 5)
        {
            float sum = 0f;
            for (int h = 1; h <= harmonics; h++)
            {
                sum += Mathf.Sin(phase * h) / h;
            }
            return sum * 0.55f;
        }

        private static float SoftPulse(float phase, float duty = 0.5f)
        {
            float s1 = SoftSaw(phase, 4);
            float s2 = SoftSaw(phase + duty * Mathf.PI * 2f, 4);
            return (s1 - s2) * 0.7f;
        }

        private static float HashNoise(int index)
        {
            uint n = (uint)(index * 747796405 + 2891336453);
            n = ((n >> ((int)((n >> 28) + 4))) ^ n) * 277803737;
            n = (n >> 22) ^ n;
            return ((n & 0xFFFF) / 32767.5f) - 1f;
        }

        // ================= 1. BACKGROUND MUSIC SYNTHESIS (60-SECOND MULTI-SECTION COMPOSITIONS) =================

        /// <summary>
        /// 1. Main Menu (60s): Mysterious space ambience, deep synthesizers, evolving 4-chord orbital progression (Dm9 -> Bbmaj7#11 -> Gm9 -> Asus4/A7b9).
        /// </summary>
        private static void GenerateMusicMainMenu(string path, float duration)
        {
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float[] roots = { 36.71f, 29.14f, 49.00f, 55.00f }; // D1, Bb0, G1, A1
            float[][] chords = new float[][]
            {
                new float[] { 146.83f, 174.61f, 220.00f, 261.63f, 329.63f }, // Dm9
                new float[] { 116.54f, 146.83f, 174.61f, 220.00f, 293.66f }, // Bbmaj9
                new float[] { 196.00f, 233.08f, 293.66f, 349.23f, 440.00f }, // Gm9
                new float[] { 110.00f, 164.81f, 220.00f, 233.08f, 329.63f }  // A7b9sus
            };

            float lpState = 0f;
            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float cycle = t / duration;

                // 15-second harmonic sections across 60s
                int sec = Mathf.Clamp((int)(t / 15.0f), 0, 3);
                float secT = t % 15.0f;
                float secEnv = Mathf.Sin(Mathf.Clamp01(secT / 1.5f) * Mathf.PI * 0.5f) * Mathf.Sin(Mathf.Clamp01((15.0f - secT) / 1.5f) * Mathf.PI * 0.5f);

                float padMod = 0.72f + 0.28f * Mathf.Sin(cycle * Mathf.PI * 8f);
                float shimmerMod = 0.5f + 0.5f * Mathf.Cos(cycle * Mathf.PI * 16f);

                float root = roots[sec];
                float[] chord = chords[sec];

                // Deep orbital analog bass (Root + Octave + 5th)
                float bass = Mathf.Sin(t * root * Mathf.PI * 2f) * 0.36f
                           + Mathf.Sin(t * root * 2f * Mathf.PI * 2f) * 0.24f
                           + SoftSaw(t * root * 3f * Mathf.PI * 2f, 4) * 0.14f;

                // Lush 5-voice detuned synthesizer pad
                float pad = (SoftSaw(t * chord[0] * 0.998f * Mathf.PI * 2f, 4)
                           + SoftSaw(t * chord[1] * 1.002f * Mathf.PI * 2f, 4) * 0.85f
                           + SoftSaw(t * chord[2] * 0.999f * Mathf.PI * 2f, 3) * 0.75f
                           + Mathf.Sin(t * chord[3] * Mathf.PI * 2f) * 0.65f
                           + Mathf.Sin(t * chord[4] * Mathf.PI * 2f) * 0.55f * shimmerMod) * 0.14f * padMod * (0.4f + 0.6f * secEnv);

                // Evolving space arpeggio & counter-melody (0.375s dotted-8th steps)
                int arpIdx = (int)(t / 0.375f) % chord.Length;
                float stepTime = t % 0.375f;
                float arpEnv = Mathf.Sin(Mathf.Clamp01(stepTime / 0.03f) * Mathf.PI * 0.5f) * Mathf.Exp(-stepTime * 5.0f);
                float arpFreq = chord[arpIdx] * ((sec >= 2 && (int)(t / 0.375f) % 2 == 0) ? 2f : 1f);
                float arp = (Mathf.Sin(t * arpFreq * Mathf.PI * 2f) + 0.35f * Mathf.Sin(t * arpFreq * 2f * Mathf.PI * 2f)) * arpEnv * 0.17f;

                // Subtle rhythmic low pulse & filtered cosmic texture
                float pulseGate = 0.80f + 0.20f * Mathf.Sin(t * (4f / 3f) * Mathf.PI * 2f);
                lpState = Mathf.Lerp(lpState, HashNoise(i), 0.03f);

                samples[i] = Mathf.Clamp((bass * pulseGate + pad + arp + lpState * 0.03f) * 0.82f, -0.95f, 0.95f);
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// 2. Training Module — Sector 01 (60s): Calm futuristic electronic ambience (Cmaj9 -> Am11 -> Fmaj7#11 -> G6sus4).
        /// </summary>
        private static void GenerateMusicTraining(string path, float duration)
        {
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float[] roots = { 65.41f, 55.00f, 43.65f, 49.00f }; // C2, A1, F1, G1
            float[][] chords = new float[][]
            {
                new float[] { 261.63f, 329.63f, 392.00f, 493.88f, 587.33f }, // Cmaj9
                new float[] { 220.00f, 261.63f, 329.63f, 392.00f, 440.00f }, // Am11
                new float[] { 174.61f, 220.00f, 261.63f, 329.63f, 493.88f }, // Fmaj7#11
                new float[] { 196.00f, 261.63f, 293.66f, 392.00f, 440.00f }  // G6sus4
            };

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float cycle = t / duration;

                int sec = Mathf.Clamp((int)(t / 15.0f), 0, 3);
                float rootFreq = roots[sec];
                float[] chord = chords[sec];

                float lfo = 0.78f + 0.22f * Mathf.Sin(cycle * Mathf.PI * 12f);

                // Warm laboratory sub-bass
                float subBass = Mathf.Sin(t * rootFreq * Mathf.PI * 2f) * 0.34f
                              + Mathf.Sin(t * rootFreq * 2f * Mathf.PI * 2f) * 0.17f;

                // Clean glass synthesizer pad
                float pad = (Mathf.Sin(t * chord[0] * Mathf.PI * 2f)
                           + Mathf.Sin(t * chord[1] * Mathf.PI * 2f) * 0.85f
                           + SoftSaw(t * chord[2] * 0.5f * Mathf.PI * 2f, 3) * 0.65f
                           + Mathf.Sin(t * chord[3] * Mathf.PI * 2f) * 0.45f) * 0.14f * lfo;

                // Evolving 8th-note electronic synth sequence (0.25s per step)
                int step = (int)(t / 0.25f);
                int noteIdx = (step + sec) % chord.Length;
                float stepT = t % 0.25f;
                float pluckEnv = Mathf.Exp(-stepT * 9.5f);
                float pFreq = chord[noteIdx];
                float pluck = Mathf.Sin(t * pFreq * Mathf.PI * 2f + Mathf.Sin(t * pFreq * 2f * Mathf.PI * 2f) * 0.6f * pluckEnv) * pluckEnv * 0.16f;

                // Soft electronic brush pulse on quarter beats in sections 2-4
                float beatT = t % 0.5f;
                float softKick = (sec >= 1) ? Mathf.Sin(beatT * Mathf.Lerp(110f, 48f, Mathf.Clamp01(beatT / 0.08f)) * Mathf.PI * 2f) * Mathf.Exp(-beatT * 20f) * 0.18f : 0f;

                samples[i] = Mathf.Clamp((subBass + pad + pluck + softKick) * 0.80f, -0.95f, 0.95f);
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// 3. Reactor Room — Sector 02 (60s): Industrial electronic music with mechanical percussion, gritty FM bass, and evolving turbine riffs.
        /// </summary>
        private static void GenerateMusicReactor(string path, float duration)
        {
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float[][] bassPatterns = new float[][]
            {
                new float[] { 55.00f, 55.00f, 65.41f, 55.00f, 73.42f, 55.00f, 61.74f, 55.00f }, // A1 riff
                new float[] { 65.41f, 65.41f, 73.42f, 65.41f, 82.41f, 73.42f, 65.41f, 55.00f }, // C2 shift
                new float[] { 49.00f, 49.00f, 58.27f, 49.00f, 65.41f, 58.27f, 55.00f, 49.00f }, // G1 heavy drive
                new float[] { 55.00f, 73.42f, 65.41f, 82.41f, 73.42f, 65.41f, 61.74f, 55.00f }  // Climax industrial sequence
            };

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                int sec = Mathf.Clamp((int)(t / 15.0f), 0, 3);
                float[] bassPat = bassPatterns[sec];

                float beatTime = t % 0.5f;         // 120 BPM quarter note
                float sixteenthTime = t % 0.125f;  // 16th note
                int step8 = (int)(t / 0.25f) % bassPat.Length;

                // Heavy Industrial Kick
                float kickEnv = Mathf.Exp(-beatTime * 16f);
                float kickFreq = Mathf.Lerp(138f, 44f, Mathf.Clamp01(beatTime / 0.08f));
                float kick = Mathf.Sin(beatTime * kickFreq * Mathf.PI * 2f) * kickEnv * 0.38f;

                // Mechanical metallic anvil snare on off-beats
                float barTime = t % 1.0f;
                float clang = 0f;
                if (barTime >= 0.5f)
                {
                    float st = barTime - 0.5f;
                    float clangEnv = Mathf.Exp(-st * 22f);
                    float metalTone = Mathf.Sin(st * 420f * Mathf.PI * 2f) + Mathf.Sin(st * 675f * Mathf.PI * 2f) * 0.7f;
                    clang = (metalTone * 0.4f + HashNoise(i) * 0.6f) * clangEnv * 0.26f;
                }

                // Pneumatic 16th hi-hat groove
                float hatEnv = Mathf.Exp(-sixteenthTime * 46f);
                float hat = HashNoise(i + 1024) * hatEnv * ((sec % 2 == 1) ? 0.11f : 0.07f);

                // Gritty industrial FM synth bass
                float bFreq = bassPat[step8];
                float bassEnv = Mathf.Exp(-(t % 0.25f) * 5.5f);
                float mod = Mathf.Sin(t * bFreq * 2f * Mathf.PI * 2f) * (1.2f + 0.4f * sec) * bassEnv;
                float bass = Mathf.Sin(t * bFreq * Mathf.PI * 2f + mod) * 0.32f;

                // Dark reactor drone pad & thermal lead harmonic
                float droneRoot = bassPat[0] * 2f;
                float drone = (SoftSaw(t * droneRoot * Mathf.PI * 2f, 4) + SoftSaw(t * droneRoot * 1.5f * Mathf.PI * 2f, 3) * 0.7f) * 0.13f;

                samples[i] = Mathf.Clamp((kick + clang + hat + bass + drone) * 0.82f, -0.95f, 0.95f);
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// 4. Power Grid — Sector 03 (60s): Energetic synthesizers and rhythmic electronic pulses (Em -> Cmaj7 -> D6 -> Bm7).
        /// </summary>
        private static void GenerateMusicPowerGrid(string path, float duration)
        {
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float[] bassRoots = { 82.41f, 65.41f, 73.42f, 61.74f }; // E2, C2, D2, B1
            float[][] seqPatterns = new float[][]
            {
                new float[] { 164.81f, 246.94f, 329.63f, 392.00f, 493.88f, 392.00f, 329.63f, 246.94f },
                new float[] { 130.81f, 196.00f, 261.63f, 329.63f, 392.00f, 329.63f, 261.63f, 196.00f },
                new float[] { 146.83f, 220.00f, 293.66f, 369.99f, 440.00f, 369.99f, 293.66f, 220.00f },
                new float[] { 123.47f, 185.00f, 246.94f, 293.66f, 369.99f, 493.88f, 369.99f, 246.94f }
            };

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                int sec = Mathf.Clamp((int)(t / 15.0f), 0, 3);
                float[] seqNotes = seqPatterns[sec];
                float rootBass = bassRoots[sec];

                float stepDur = 0.125f; // 16th notes at 120 BPM
                int step = (int)(t / stepDur) % seqNotes.Length;
                float stepT = t % stepDur;

                // Driving 4-on-the-floor electronic pulse kick
                float beatT = t % 0.5f;
                float kickEnv = Mathf.Exp(-beatT * 18f);
                float kick = Mathf.Sin(beatT * Mathf.Lerp(142f, 46f, Mathf.Clamp01(beatT / 0.07f)) * Mathf.PI * 2f) * kickEnv * 0.35f;

                // Crisp electronic snare on beats 2 & 4
                float barT = t % 1.0f;
                float snare = (barT >= 0.5f) ? HashNoise(i) * Mathf.Exp(-(barT - 0.5f) * 28f) * 0.18f : 0f;

                // Driving 8th-note sub-bass pulse
                float eighthT = t % 0.25f;
                float bassEnv = Mathf.Exp(-eighthT * 8.5f);
                float bass = SoftPulse(t * rootBass * Mathf.PI * 2f, 0.35f) * bassEnv * 0.31f;

                // Energetic rhythmic synth arp
                float arpEnv = Mathf.Exp(-stepT * 13f);
                float arpFreq = seqNotes[step];
                float arp = SoftSaw(t * arpFreq * Mathf.PI * 2f, 5) * arpEnv * 0.25f;

                // High-voltage shimmer chord
                float pad = (Mathf.Sin(t * seqNotes[2] * Mathf.PI * 2f) + Mathf.Sin(t * seqNotes[4] * Mathf.PI * 2f) * 0.75f) * 0.11f;

                samples[i] = Mathf.Clamp((kick + snare + bass + arp + pad) * 0.80f, -0.95f, 0.95f);
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// 5. Quantum Core — Sector 04 (60s): Mysterious experimental sci-fi ambience with FM bell harmonics, Lydian intervals, and gravity modulation.
        /// </summary>
        private static void GenerateMusicQuantumCore(string path, float duration)
        {
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float[] subRoots = { 43.65f, 49.00f, 36.71f, 41.20f }; // F1, G1, D1, E1
            float[][] quantumScales = new float[][]
            {
                new float[] { 349.23f, 392.00f, 440.00f, 493.88f, 523.25f, 659.25f, 493.88f, 440.00f }, // F Lydian
                new float[] { 392.00f, 440.00f, 493.88f, 554.37f, 587.33f, 739.99f, 587.33f, 493.88f }, // G Lydian
                new float[] { 293.66f, 329.63f, 369.99f, 415.30f, 440.00f, 554.37f, 440.00f, 369.99f }, // D Lydian
                new float[] { 329.63f, 369.99f, 415.30f, 466.16f, 493.88f, 622.25f, 493.88f, 415.30f }  // E Lydian
            };

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float cycle = t / duration;
                int sec = Mathf.Clamp((int)(t / 15.0f), 0, 3);

                float root = subRoots[sec];
                float[] qNotes = quantumScales[sec];

                float warp = Mathf.Sin(cycle * Mathf.PI * 16f) * 0.45f;
                float lfo = 0.68f + 0.32f * Mathf.Cos(cycle * Mathf.PI * 8f);

                // Deep Quantum Sub Drone
                float sub = Mathf.Sin(t * root * Mathf.PI * 2f + warp) * 0.34f
                          + Mathf.Sin(t * root * 2f * Mathf.PI * 2f) * 0.19f;

                // Evolving experimental texture pad
                float pad = (SoftSaw(t * root * 4f * Mathf.PI * 2f, 4)
                           + Mathf.Sin(t * qNotes[3] * 0.5f * Mathf.PI * 2f + Mathf.Sin(t * 2.5f)) * 0.8f
                           + Mathf.Sin(t * qNotes[5] * 0.5f * Mathf.PI * 2f) * 0.7f) * 0.15f * lfo;

                // Metallic FM glassy quantum bell every 0.375s
                int step = (int)(t / 0.375f) % qNotes.Length;
                float noteT = t % 0.375f;
                float bellEnv = Mathf.Exp(-noteT * 6.0f);
                float carrier = qNotes[step];
                float modulator = carrier * 1.414f;
                float fmBell = Mathf.Sin(t * carrier * Mathf.PI * 2f + Mathf.Sin(t * modulator * Mathf.PI * 2f) * 1.3f * bellEnv) * bellEnv * 0.19f;

                samples[i] = Mathf.Clamp((sub + pad + fmBell) * 0.80f, -0.95f, 0.95f);
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// 6. Escape Pod Bay — Sector 05 (60s): Intense cinematic electronic music with an urgent evacuation atmosphere (Cm -> Ab -> Fm -> G7b9).
        /// </summary>
        private static void GenerateMusicEscapeBay(string path, float duration)
        {
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float[][] ostinatos = new float[][]
            {
                new float[] { 130.81f, 130.81f, 196.00f, 130.81f, 207.65f, 196.00f, 155.56f, 138.59f }, // Cm Phrygian
                new float[] { 103.83f, 103.83f, 155.56f, 103.83f, 196.00f, 155.56f, 130.81f, 116.54f }, // Abmaj7 tension
                new float[] { 87.31f,  87.31f,  130.81f, 87.31f,  155.56f, 130.81f, 116.54f, 103.83f }, // Fm9 drive
                new float[] { 98.00f,  98.00f,  146.83f, 98.00f,  207.65f, 196.00f, 155.56f, 146.83f }  // G7b9 climax
            };

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                int sec = Mathf.Clamp((int)(t / 15.0f), 0, 3);
                float[] ostinato = ostinatos[sec];

                float stepDur = 0.125f;
                int step = (int)(t / stepDur) % ostinato.Length;
                float stepT = t % stepDur;

                // Urgent double-time heartbeat percussion (every 0.25s)
                float pulseT = t % 0.25f;
                float kickEnv = Mathf.Exp(-pulseT * 20f);
                float kick = Mathf.Sin(pulseT * Mathf.Lerp(155f, 50f, Mathf.Clamp01(pulseT / 0.06f)) * Mathf.PI * 2f) * kickEnv * 0.36f;

                // Offbeat industrial snare impact
                float halfBar = t % 0.5f;
                float snare = 0f;
                if (halfBar >= 0.25f)
                {
                    float st = halfBar - 0.25f;
                    float sEnv = Mathf.Exp(-st * 26f);
                    snare = (HashNoise(i) * 0.7f + Mathf.Sin(st * 240f * Mathf.PI * 2f) * 0.4f) * sEnv * 0.23f;
                }

                // Driving 16th-note evacuation bass ostinato
                float bFreq = ostinato[step];
                float bEnv = Mathf.Exp(-stepT * 12f);
                float bass = SoftSaw(t * bFreq * Mathf.PI * 2f, 5) * bEnv * 0.33f;

                // Dramatic evacuation brassy synth chord & high lead
                float chordRoot = ostinato[0] * 2f;
                float pad = (SoftSaw(t * chordRoot * Mathf.PI * 2f, 4) + SoftSaw(t * chordRoot * 1.5f * Mathf.PI * 2f, 4) * 0.8f) * 0.15f;

                samples[i] = Mathf.Clamp((kick + snare + bass + pad) * 0.82f, -0.95f, 0.95f);
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// 7. Mission Complete Cue: Short triumphant futuristic musical fanfare (C4 -> G4 -> C5 -> E5 -> G5 bright synth chord).
        /// </summary>
        private static void GenerateCueMissionComplete(string path)
        {
            float duration = 2.4f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float masterEnv = t < 0.8f ? 1f : Mathf.Exp(-(t - 0.8f) * 1.8f);

                // Ascending arpeggio intro into full triumphant chord
                float leadFreq = t < 0.14f ? 261.63f : (t < 0.28f ? 392.00f : (t < 0.42f ? 523.25f : 659.25f));
                float noteStart = t < 0.14f ? 0f : (t < 0.28f ? 0.14f : (t < 0.42f ? 0.28f : 0.42f));
                float noteEnv = Mathf.Exp(-(t - noteStart) * (t < 0.42f ? 9f : 1.5f));

                float lead = (SoftSaw(t * leadFreq * Mathf.PI * 2f, 5) + Mathf.Sin(t * leadFreq * 2f * Mathf.PI * 2f) * 0.4f) * noteEnv * 0.35f;

                // Rich Cmaj9 triumphant sustain chord from t = 0.42s onward
                float chord = 0f;
                if (t >= 0.42f)
                {
                    float ct = t - 0.42f;
                    float cEnv = Mathf.Sin(Mathf.Clamp01(ct / 0.05f) * Mathf.PI * 0.5f) * Mathf.Exp(-ct * 1.4f);
                    chord = (SoftSaw(t * 130.81f * Mathf.PI * 2f, 4) * 0.8f
                           + SoftSaw(t * 261.63f * Mathf.PI * 2f, 4) * 0.7f
                           + SoftSaw(t * 329.63f * Mathf.PI * 2f, 4) * 0.7f
                           + SoftSaw(t * 392.00f * Mathf.PI * 2f, 4) * 0.7f
                           + Mathf.Sin(t * 587.33f * Mathf.PI * 2f) * 0.5f) * 0.16f * cEnv;
                }

                samples[i] = Mathf.Clamp((lead + chord) * masterEnv * 0.85f, -0.95f, 0.95f);
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// 8. Game Over Cue: Short ambient failure cue (descending minor-second power-down synth & sub drop).
        /// </summary>
        private static void GenerateCueGameOver(string path)
        {
            float duration = 1.6f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float phase = 0f;
            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 2.0f);

                // Descending pitch drop 220Hz -> 55Hz
                float freq = Mathf.Lerp(220f, 55f, Mathf.Pow(t / duration, 0.55f));
                phase += freq / SampleRate * Mathf.PI * 2f;

                float saw = SoftSaw(phase, 4) * 0.45f;
                float dissonance = SoftSaw(phase * 1.059f, 3) * 0.25f; // Minor second tension
                float sub = Mathf.Sin(phase * 0.5f) * 0.35f;

                samples[i] = Mathf.Clamp((saw + dissonance + sub) * env * 0.80f, -0.95f, 0.95f);
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Legacy seamless 4-second sub-bass spaceship drone.
        /// </summary>
        private static void GenerateAmbientHum(string path, float duration)
        {
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float progress = t / duration;

                float lfo = 0.85f + 0.15f * Mathf.Sin(progress * Mathf.PI * 2f);
                float sub1 = Mathf.Sin(t * 55f * Mathf.PI * 2f) * 0.45f;
                float sub2 = Mathf.Sin(t * 110f * Mathf.PI * 2f) * 0.25f;
                float sub3 = Mathf.Sin(t * 82.5f * Mathf.PI * 2f) * 0.15f;
                float subtleNoise = HashNoise(i) * 0.025f;

                samples[i] = (sub1 + sub2 + sub3 + subtleNoise) * lfo * 0.6f;
            }

            WriteWavFile(path, samples);
        }

        // ================= 2. ENVIRONMENTAL AMBIENCE LOOPS =================

        /// <summary>
        /// Mechanical machinery ambience: steady space station ventilation and servo hum.
        /// </summary>
        private static void GenerateAmbienceMachinery(string path, float duration)
        {
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float lpState = 0f;
            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float cycle = t / duration;

                float fanRhythm = 0.78f + 0.22f * Mathf.Sin(cycle * Mathf.PI * 8f);
                float lowHum = Mathf.Sin(t * 60f * Mathf.PI * 2f) * 0.35f + Mathf.Sin(t * 120f * Mathf.PI * 2f) * 0.18f;

                // Filtered ventilation airflow
                lpState = Mathf.Lerp(lpState, HashNoise(i), 0.08f);
                samples[i] = (lowHum + lpState * 0.25f) * fanRhythm * 0.45f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Reactor ambience: deep magnetic confinement thrum and plasma core oscillation.
        /// </summary>
        private static void GenerateAmbienceReactor(string path, float duration)
        {
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float cycle = t / duration;

                float throb = 0.65f + 0.35f * Mathf.Sin(cycle * Mathf.PI * 16f); // 4Hz core pulse
                float coreDrone = Mathf.Sin(t * 48f * Mathf.PI * 2f) * 0.45f
                                + SoftSaw(t * 96f * Mathf.PI * 2f, 3) * 0.25f
                                + Mathf.Sin(t * 144f * Mathf.PI * 2f) * 0.15f;

                samples[i] = coreDrone * throb * 0.50f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Energy generator ambience: high-voltage transformer hum and subtle electric harmonic shimmer.
        /// </summary>
        private static void GenerateAmbienceGenerator(string path, float duration)
        {
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float cycle = t / duration;

                float mod = 0.75f + 0.25f * Mathf.Sin(cycle * Mathf.PI * 12f);
                float hum100 = Mathf.Sin(t * 100f * Mathf.PI * 2f) * 0.35f;
                float hum200 = SoftPulse(t * 200f * Mathf.PI * 2f, 0.4f) * 0.20f;
                float coilShimmer = Mathf.Sin(t * 600f * Mathf.PI * 2f + Mathf.Sin(cycle * Mathf.PI * 8f) * 2f) * 0.10f;

                samples[i] = (hum100 + hum200 + coilShimmer) * mod * 0.45f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Emergency alarm ambience: atmospheric low-key evacuation klaxon pulse + station rumble.
        /// </summary>
        private static void GenerateAmbienceAlarm(string path, float duration)
        {
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float cycle = t / duration;
                float klaxonCycle = (t % 2.0f) / 2.0f; // 2-second periodic siren pulse

                float sirenEnv = Mathf.Pow(Mathf.Sin(klaxonCycle * Mathf.PI), 2f);
                float sirenFreq = Mathf.Lerp(340f, 460f, Mathf.Sin(klaxonCycle * Mathf.PI));
                float siren = (Mathf.Sin(t * sirenFreq * Mathf.PI * 2f) + 0.3f * Mathf.Sin(t * sirenFreq * 1.5f * Mathf.PI * 2f)) * sirenEnv * 0.22f;

                float rumble = Mathf.Sin(t * 52f * Mathf.PI * 2f) * (0.8f + 0.2f * Mathf.Sin(cycle * Mathf.PI * 4f)) * 0.32f;

                samples[i] = (siren + rumble) * 0.48f;
            }

            WriteWavFile(path, samples);
        }

        // ================= 3. SOUND EFFECTS SYNTHESIS =================

        /// <summary>
        /// Gravity inversion pulse: pitch sweep warp followed by magnetic clamp snap.
        /// </summary>
        private static void GenerateGravitySwitch(string path)
        {
            float duration = 0.38f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float phase = 0f;
            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float env = 1f - (t / duration);

                float freq = Mathf.Lerp(880f, 150f, Mathf.Pow(t / duration, 0.58f));
                phase += freq / SampleRate * Mathf.PI * 2f;

                float sine = Mathf.Sin(phase);
                float harmonic = Mathf.Sin(phase * 1.5f) * 0.3f;
                float snap = 0f;
                if (t >= 0.10f && t <= 0.16f)
                {
                    snap = Mathf.Sin((t - 0.10f) * 480f * Mathf.PI * 2f) * (1f - (t - 0.10f) / 0.06f) * 0.75f;
                }

                samples[i] = (sine * 0.55f + harmonic + snap) * env;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Gravity ability ready chime: crisp high-tech double-harmonic readiness ping.
        /// </summary>
        private static void GenerateGravityReady(string path)
        {
            float duration = 0.20f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float freq = (t < 0.07f) ? 880f : 1318.5f; // A5 -> E6
                float localT = (t < 0.07f) ? t : (t - 0.07f);
                float env = Mathf.Exp(-localT * 24f);

                float tone = Mathf.Sin(t * freq * Mathf.PI * 2f) + 0.3f * Mathf.Sin(t * freq * 2f * Mathf.PI * 2f);
                samples[i] = tone * env * 0.45f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Jump sound: pneumatic thruster burst + low-frequency punch.
        /// </summary>
        private static void GenerateJump(string path)
        {
            float duration = 0.22f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float phase = 0f;
            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 14f);

                float freq = Mathf.Lerp(120f, 300f, t / duration);
                phase += freq / SampleRate * Mathf.PI * 2f;

                float tone = Mathf.Sin(phase);
                float hiss = HashNoise(i) * 0.38f * env;

                samples[i] = (tone * 0.7f + hiss) * env;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Landing sound: solid magnetized boot impact thud on metallic deck plate + brief servo settle.
        /// </summary>
        private static void GenerateLand(string path)
        {
            float duration = 0.16f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float phase = 0f;
            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 25f);

                float freq = Mathf.Lerp(165f, 52f, Mathf.Clamp01(t / 0.09f));
                phase += freq / SampleRate * Mathf.PI * 2f;

                float thud = Mathf.Sin(phase) * 0.7f;
                float clank = Mathf.Sin(t * 540f * Mathf.PI * 2f) * Mathf.Exp(-t * 45f) * 0.35f;
                float grit = HashNoise(i) * Mathf.Exp(-t * 55f) * 0.25f;

                samples[i] = (thud + clank + grit) * env * 0.80f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Footstep sound: brief metallic clink on steel deck plate.
        /// </summary>
        private static void GenerateFootstep(string path)
        {
            float duration = 0.07f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 60f);

                float metal = Mathf.Sin(t * 680f * Mathf.PI * 2f) * 0.5f;
                float click = HashNoise(i) * 0.5f;

                samples[i] = (metal + click) * env * 0.45f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Menu panel transition sound: futuristic holographic sweep whoosh.
        /// </summary>
        private static void GenerateMenuTransition(string path)
        {
            float duration = 0.26f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float phase = 0f;
            float lpNoise = 0f;
            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float norm = t / duration;
                float env = Mathf.Sin(norm * Mathf.PI);

                float freq = Mathf.Lerp(320f, 1180f, norm);
                phase += freq / SampleRate * Mathf.PI * 2f;

                lpNoise = Mathf.Lerp(lpNoise, HashNoise(i), 0.18f);
                float tone = Mathf.Sin(phase) * 0.4f;

                samples[i] = (tone + lpNoise * 0.5f) * env * 0.55f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Electrical hazard sound: high-voltage plasma arc crackle and zap.
        /// </summary>
        private static void GenerateHazardZap(string path)
        {
            float duration = 0.42f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 7.5f);

                float buzz = SoftSaw(t * 125f * Mathf.PI * 2f, 6) * 0.45f;
                float crackle = HashNoise(i) * 0.55f;
                float sub = Mathf.Sin(t * 62.5f * Mathf.PI * 2f) * 0.3f;

                samples[i] = (buzz + crackle + sub) * env * 0.72f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Player death sound: suit breach alarm impact + descending telemetry power-down.
        /// </summary>
        private static void GeneratePlayerDeath(string path)
        {
            float duration = 0.58f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float phase = 0f;
            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 4.5f);

                float freq = Mathf.Lerp(540f, 75f, Mathf.Pow(t / duration, 0.5f));
                phase += freq / SampleRate * Mathf.PI * 2f;

                float impact = HashNoise(i) * Mathf.Exp(-t * 18f) * 0.55f;
                float alarmTone = SoftSaw(phase, 4) * 0.55f;
                float sub = Mathf.Sin(phase * 0.5f) * 0.35f;

                samples[i] = (impact + alarmTone + sub) * env * 0.78f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Mission completion SFX: uplifting telemetry lock chime (C5 -> E5 -> G5 -> C6).
        /// </summary>
        private static void GenerateMissionCompleteSfx(string path)
        {
            float duration = 0.75f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.50f };
            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                int idx = Mathf.Clamp((int)(t / 0.14f), 0, notes.Length - 1);
                float localT = t - idx * 0.14f;
                float env = Mathf.Exp(-localT * (idx == 3 ? 5f : 11f));

                float freq = notes[idx];
                float tone = Mathf.Sin(t * freq * Mathf.PI * 2f) + 0.3f * Mathf.Sin(t * freq * 2f * Mathf.PI * 2f);
                samples[i] = tone * env * 0.60f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Checkpoint activation: ascending harmonic chime (C5 -> E5).
        /// </summary>
        private static void GenerateCheckpointChime(string path)
        {
            float duration = 0.45f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float freq = t < 0.18f ? 523.25f : 659.25f;
                float noteT = t < 0.18f ? t : (t - 0.18f);
                float env = Mathf.Exp(-noteT * 8f);

                float tone = Mathf.Sin(t * freq * Mathf.PI * 2f);
                float overtone = Mathf.Sin(t * freq * 2f * Mathf.PI * 2f) * 0.25f;

                samples[i] = (tone + overtone) * env * 0.65f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Door airlock opening: pneumatic hiss + heavy mechanical slide.
        /// </summary>
        private static void GenerateDoorAirlock(string path)
        {
            float duration = 0.65f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float envHiss = Mathf.Exp(-t * 5f);
                float envClank = t > 0.3f ? Mathf.Exp(-(t - 0.3f) * 12f) : 0f;

                float hiss = HashNoise(i) * 0.45f * envHiss;
                float thud = Mathf.Sin((t - 0.3f) * 85f * Mathf.PI * 2f) * 0.6f * envClank;

                samples[i] = (hiss + thud) * 0.6f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Crisp sci-fi UI selection blip (1200Hz to 2200Hz quick chirp).
        /// </summary>
        private static void GenerateUIClick(string path)
        {
            float duration = 0.08f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 45f);
                float freq = Mathf.Lerp(1200f, 2200f, t / duration);
                float tone = Mathf.Sin(t * freq * Mathf.PI * 2f);
                float sub = Mathf.Sin(t * (freq * 0.5f) * Mathf.PI * 2f) * 0.3f;
                samples[i] = (tone + sub) * env * 0.7f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Gentle high-tech UI hover hum/chirp (2400Hz soft blip).
        /// </summary>
        private static void GenerateUIHover(string path)
        {
            float duration = 0.05f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 60f);
                float tone = Mathf.Sin(t * 2400f * Mathf.PI * 2f);
                samples[i] = tone * env * 0.35f;
            }

            WriteWavFile(path, samples);
        }

        /// <summary>
        /// Sci-Fi access denied / locked buzzer (double low square buzz 140Hz).
        /// </summary>
        private static void GenerateUIDenied(string path)
        {
            float duration = 0.22f;
            int totalSamples = Mathf.RoundToInt(SampleRate * duration);
            float[] samples = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float burst = (t < 0.09f) ? Mathf.Exp(-t * 20f) : (t > 0.11f) ? Mathf.Exp(-(t - 0.11f) * 20f) : 0f;
                float tone = Mathf.Sign(Mathf.Sin(t * 140f * Mathf.PI * 2f)) * 0.5f;
                samples[i] = tone * burst * 0.6f;
            }

            WriteWavFile(path, samples);
        }

        // ================= WAV FILE WRITER =================
        private static void WriteWavFile(string path, float[] samples)
        {
            using (FileStream fs = new FileStream(path, FileMode.Create))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                int sampleCount = samples.Length;
                int byteRate = SampleRate * 2;
                int dataChunkSize = sampleCount * 2;
                int fileSize = 36 + dataChunkSize;

                bw.Write(new char[4] { 'R', 'I', 'F', 'F' });
                bw.Write(fileSize);
                bw.Write(new char[4] { 'W', 'A', 'V', 'E' });

                bw.Write(new char[4] { 'f', 'm', 't', ' ' });
                bw.Write(16);
                bw.Write((short)1);
                bw.Write((short)1);
                bw.Write(SampleRate);
                bw.Write(byteRate);
                bw.Write((short)2);
                bw.Write((short)16);

                bw.Write(new char[4] { 'd', 'a', 't', 'a' });
                bw.Write(dataChunkSize);

                for (int i = 0; i < sampleCount; i++)
                {
                    float clamped = Mathf.Clamp(samples[i], -1f, 1f);
                    short pcmSample = (short)(clamped * 32767f);
                    bw.Write(pcmSample);
                }
            }

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            AudioImporter importer = AssetImporter.GetAtPath(path) as AudioImporter;
            if (importer != null)
            {
                AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.preloadAudioData = true;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = 0.85f;
                importer.defaultSampleSettings = settings;
                importer.forceToMono = true;
                importer.loadInBackground = false;
                importer.SaveAndReimport();
            }
        }
    }
}
#endif
