using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SaberPop.Gameplay
{
    // Sons de sabre laser intégrés au mod (fichiers WAV dans la DLL, générés pour SaberPop, sans extrait de film).
    // Chaque style a deux sons : ouverture (allumage) et fermeture (extinction), choisis ensemble
    // par la liste « Sound style » du menu.
    internal static class SoundLibrary
    {
        // Nom affiché dans le menu → lettre du fichier (open_X.wav / close_X.wav) → catégorie du menu.
        private static readonly (string Name, string Letter, string Category)[] Sounds =
        {
            ("Classic Jedi", "A", "Lightsaber"),
            ("Red Sith", "B", "Lightsaber"),
            ("Deep Master", "C", "Lightsaber"),
            ("Swift Padawan", "D", "Lightsaber"),
            ("Unstable Blade", "E", "Lightsaber"),
            ("Double Blade", "F", "Lightsaber"),
            ("Steady Hum", "G", "Lightsaber"),
            ("Explosive Ignition", "H", "Lightsaber"),
            // Épées : la lame sort du fourreau en frottant puis « shing » ; au rangement, frottement puis la garde claque.
            ("Rapier", "S01", "Light Blade"),
            ("Light Sword", "S02", "Light Blade"),
            ("Sword", "S03", "Sword"),
            ("Heavy Sword", "S04", "Heavy Sword"),
            ("Two-Handed Sword", "S05", "Heavy Sword"),
            ("Dagger", "S06", "Light Blade"),
            ("Cavalry Saber", "S07", "Saber"),
            ("Katana", "S08", "Saber"),
            ("Bastard Sword", "S09", "Sword"),
            ("Claymore", "S10", "Heavy Sword"),
        };

        public const string Default = "Classic Jedi";

        // Catégories, dans l'ordre du menu.
        public static readonly string[] Categories = { "Lightsaber", "Light Blade", "Saber", "Sword", "Heavy Sword" };

        public static List<object> NamesIn(string category)
        {
            var list = new List<object>();
            foreach (var s in Sounds)
                if (s.Category == category)
                    list.Add(s.Name);
            return list;
        }

        public static string CategoryOf(string name)
        {
            foreach (var s in Sounds)
                if (s.Name == name)
                    return s.Category;
            return Categories[0];
        }

        public static IEnumerable<string> Names
        {
            get { foreach (var s in Sounds) yield return s.Name; }
        }

        private static readonly Dictionary<string, AudioClip> Cache = new Dictionary<string, AudioClip>();

        public static AudioClip GetOpen(string name) => Get("open", name);

        public static AudioClip GetClose(string name) => Get("close", name);

        private static AudioClip Get(string kind, string name)
        {
            string letter = "A";
            foreach (var s in Sounds)
            {
                if (s.Name == name)
                    letter = s.Letter;
            }

            return Load($"SaberPop.Sounds.{kind}_{letter}.wav");
        }

        private static AudioClip Load(string resource)
        {
            if (Cache.TryGetValue(resource, out var cached) && cached != null)
                return cached;

            try
            {
                using (var stream = typeof(SoundLibrary).Assembly.GetManifestResourceStream(resource))
                {
                    if (stream == null)
                    {
                        Plugin.Log.Error($"Sound not found: {resource}");
                        return null;
                    }
                    var clip = LoadWav(stream, resource);
                    UnityEngine.Object.DontDestroyOnLoad(clip);
                    Cache[resource] = clip;
                    return clip;
                }
            }
            catch (Exception ex)
            {
                Plugin.Log.Error($"Could not load {resource}: {ex}");
                return null;
            }
        }

        // Lecteur WAV minimal : PCM 16 bits, mono ou stéréo.
        private static AudioClip LoadWav(Stream stream, string name)
        {
            using (var reader = new BinaryReader(stream))
            {
                if (new string(reader.ReadChars(4)) != "RIFF")
                    throw new InvalidDataException("not a RIFF file");
                reader.ReadInt32();
                if (new string(reader.ReadChars(4)) != "WAVE")
                    throw new InvalidDataException("not a WAVE file");

                int channels = 1, sampleRate = 44100, bits = 16;
                float[] samples = null;

                while (reader.BaseStream.Position + 8 <= reader.BaseStream.Length)
                {
                    string id = new string(reader.ReadChars(4));
                    int size = reader.ReadInt32();
                    if (id == "fmt ")
                    {
                        reader.ReadInt16(); // format (1 = PCM)
                        channels = reader.ReadInt16();
                        sampleRate = reader.ReadInt32();
                        reader.ReadInt32();
                        reader.ReadInt16();
                        bits = reader.ReadInt16();
                        if (size > 16)
                            reader.ReadBytes(size - 16);
                    }
                    else if (id == "data")
                    {
                        if (bits != 16)
                            throw new InvalidDataException("only 16-bit PCM is supported");
                        int count = size / 2;
                        samples = new float[count];
                        for (int i = 0; i < count; i++)
                            samples[i] = reader.ReadInt16() / 32768f;
                        break;
                    }
                    else
                    {
                        reader.ReadBytes(size + (size & 1));
                    }
                }

                if (samples == null)
                    throw new InvalidDataException("no audio data");

                var clip = AudioClip.Create(name, samples.Length / channels, channels, sampleRate, false);
                clip.SetData(samples, 0);
                return clip;
            }
        }
    }
}
