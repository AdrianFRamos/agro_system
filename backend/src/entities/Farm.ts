import { Entity, PrimaryGeneratedColumn, Column, ManyToOne, OneToMany } from "typeorm";
import { User } from "./User";
import { Area } from "./Area";
import { Harvest } from "./Harvest";

@Entity()
export class Farm {
  @PrimaryGeneratedColumn()
  id!: number;

  @Column()
  name!: string;

  @Column({ nullable: true })
  location!: string;

  @Column({ type: "decimal", precision: 15, scale: 2, default: 0 })
  total_area!: number;

  @Column()
  ownerId!: number;

  @ManyToOne(() => User, (user) => user.farms)
  owner!: User;

  @OneToMany(() => Area, (area) => area.farm)
  areas!: Area[];

  @OneToMany(() => Harvest, (harvest) => harvest.farm)
  harvests!: Harvest[];

  @Column({ type: "timestamp", default: () => "CURRENT_TIMESTAMP" })
  createdAt!: Date;

  @Column({ type: "timestamp", default: () => "CURRENT_TIMESTAMP", onUpdate: "CURRENT_TIMESTAMP" })
  updatedAt!: Date;
}

