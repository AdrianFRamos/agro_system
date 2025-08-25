import { Entity, PrimaryGeneratedColumn, Column, OneToMany } from "typeorm";
import { Farm } from "./Farm";

@Entity()
export class User {
  @PrimaryGeneratedColumn()
  id!: number;

  @Column({ unique: true })
  email!: string;

  @Column()
  password!: string;

  @Column()
  name!: string;

  @OneToMany(() => Farm, (farm) => farm.owner)
  farms!: Farm[];
}

