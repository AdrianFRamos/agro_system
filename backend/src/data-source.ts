import "reflect-metadata";
import { DataSource } from "typeorm";
import { User } from "./entities/User";
import { Farm } from "./entities/Farm";
import { Area } from "./entities/Area";
import { Harvest } from "./entities/Harvest";
import { HarvestArea } from "./entities/HarvestArea";
import { Activity } from "./entities/Activity";

export const AppDataSource = new DataSource({
  type: "postgres",
  host: process.env.DB_HOST || "postgres",
  port: Number(process.env.DB_PORT) || 5432,
  username: process.env.DB_USER || "agro_user",
  password: process.env.DB_PASSWORD || "agro_pass",
  database: process.env.DB_NAME || "agro_system",
  synchronize: true, // Use synchronize: true only for development
  logging: false,
  entities: [User, Farm, Area, Harvest, HarvestArea, Activity],
  migrations: [],
  subscribers: [],
});

