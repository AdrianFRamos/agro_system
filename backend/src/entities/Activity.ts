import { Entity, PrimaryGeneratedColumn, Column, ManyToOne } from "typeorm";
import { Harvest } from "./Harvest";

@Entity()
export class Activity {
  @PrimaryGeneratedColumn()
  id!: number;

  @Column()
  harvestId!: number;

  @ManyToOne(() => Harvest, (harvest) => harvest.activities)
  harvest!: Harvest;

  @Column()
  name!: string;

  @Column()
  activityType!: string; // PLANTIO, APLICACAO, COLHEITA, etc.

  @Column({ type: "text", nullable: true })
  description!: string;

  @Column({ type: "date", nullable: true })
  plannedDate!: Date;

  @Column({ type: "date", nullable: true })
  actualDate!: Date;

  @Column({ default: "PLANEJADA" })
  status!: string; // PLANEJADA, EM_ANDAMENTO, CONCLUIDA

  @Column({ type: "decimal", precision: 15, scale: 2, default: 0 })
  cost!: number;

  @Column({ type: "timestamp", default: () => "CURRENT_TIMESTAMP" })
  createdAt!: Date;

  @Column({ type: "timestamp", default: () => "CURRENT_TIMESTAMP", onUpdate: "CURRENT_TIMESTAMP" })
  updatedAt!: Date;
}

