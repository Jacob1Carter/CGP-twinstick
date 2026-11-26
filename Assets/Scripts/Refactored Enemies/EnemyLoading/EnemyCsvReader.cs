using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public static class EnemyCsvReader
{
    public static List<EnemyStats> Read(string fPath)
    {
        List<EnemyStats> enemies = new List<EnemyStats>();

        using var reader = new StreamReader(fPath);
        reader.ReadLine();
        while (!reader.EndOfStream)
        {
            string line = reader.ReadLine();
            if (string.IsNullOrWhiteSpace(line)) continue;

            string[] cols = line.Split(",");

            string enemyName = cols[0].Trim();

            float health = float.Parse(cols[1], CultureInfo.InvariantCulture);
            float speed = float.Parse(cols[2], CultureInfo.InvariantCulture);
            float damage = float.Parse(cols[3], CultureInfo.InvariantCulture);
            float attackDistance = float.Parse(cols[4], CultureInfo.InvariantCulture);

            EnemyType enemyType = Enum.Parse<EnemyType>(cols[5]);

            EnemyStats enemyStats = new EnemyStats(enemyType, enemyName, health, speed, damage, attackDistance);
            enemies.Add(enemyStats);
        }

        return enemies;
    }
}
