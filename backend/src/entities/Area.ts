import { Entity, PrimaryGeneratedColumn, Column, ManyToOne, OneToMany } from "typeorm";
import { Farm } from "./Farm";
import { HarvestArea } from "./HarvestArea";

@Entity()
export class Area {
  @PrimaryGeneratedColumn()
  id!: number;

  @Column()
  name!: string;

  @Column()
  farmId!: number;

  @ManyToOne(() => Farm, (farm) => farm.areas)
  farm!: Farm;

  @Column({ type: "decimal", precision: 15, scale: 2 })
  size!: number;

  @Column({ type: "text", nullable: true })
  coordinates!: string;

  @Column({ nullable: true })
  soilType!: string;

  @OneToMany(() => HarvestArea, (harvestArea) => harvestArea.area)
  harvestAreas!: HarvestArea[];

  @Column({ type: "timestamp", default: () => "CURRENT_TIMESTAMP" })
  createdAt!: Date;

  @Column({ type: "timestamp", default: () => "CURRENT_TIMESTAMP", onUpdate: "CURRENT_TIMESTAMP" })
  updatedAt!: Date;
}

