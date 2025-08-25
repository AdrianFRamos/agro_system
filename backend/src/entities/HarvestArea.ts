import { Entity, PrimaryGeneratedColumn, Column, ManyToOne } from "typeorm";
import { Harvest } from "./Harvest";
import { Area } from "./Area";

@Entity()
export class HarvestArea {
  @PrimaryGeneratedColumn()
  id!: number;

  @Column()
  harvestId!: number;

  @ManyToOne(() => Harvest, (harvest) => harvest.harvestAreas)
  harvest!: Harvest;

  @Column()
  areaId!: number;

  @ManyToOne(() => Area, (area) => area.harvestAreas)
  area!: Area;

  @Column({ type: "decimal", precision: 15, scale: 2 })
  areaSize!: number;

  @Column({ type: "timestamp", default: () => "CURRENT_TIMESTAMP" })
  createdAt!: Date;
}

