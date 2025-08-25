import { Entity, PrimaryGeneratedColumn, Column, ManyToOne, OneToMany } from "typeorm";
import { Farm } from "./Farm";
import { HarvestArea } from "./HarvestArea";
import { Activity } from "./Activity";

@Entity()
export class Harvest {
  @PrimaryGeneratedColumn()
  id!: number;

  @Column()
  name!: string;

  @Column()
  farmId!: number;

  @ManyToOne(() => Farm, (farm) => farm.harvests)
  farm!: Farm;

  @Column()
  cropType!: string;

  @Column()
  season!: string;

  @Column({ type: "date", nullable: true })
  startDate!: Date;

  @Column({ type: "date", nullable: true })
  endDate!: Date;

  @Column({ default: "PLANEJADA" })
  status!: string; // PLANEJADA, EM_ANDAMENTO, CONCLUIDA

  @OneToMany(() => HarvestArea, (harvestArea) => harvestArea.harvest)
  harvestAreas!: HarvestArea[];

  @OneToMany(() => Activity, (activity) => activity.harvest)
  activities!: Activity[];

  @Column({ type: "timestamp", default: () => "CURRENT_TIMESTAMP" })
  createdAt!: Date;

  @Column({ type: "timestamp", default: () => "CURRENT_TIMESTAMP", onUpdate: "CURRENT_TIMESTAMP" })
  updatedAt!: Date;
}

