import { Router } from "express";
import { AppDataSource } from "../data-source";
import { Farm } from "../entities/Farm";
import { Area } from "../entities/Area";
import { Harvest } from "../entities/Harvest";
import { HarvestArea } from "../entities/HarvestArea";
import { Activity } from "../entities/Activity";

const router = Router();
const farmRepository = AppDataSource.getRepository(Farm);
const areaRepository = AppDataSource.getRepository(Area);
const harvestRepository = AppDataSource.getRepository(Harvest);
const harvestAreaRepository = AppDataSource.getRepository(HarvestArea);
const activityRepository = AppDataSource.getRepository(Activity);

// Middleware de autenticação (simplificado para o exemplo)
const authenticateToken = (req: any, res: any, next: any) => {
  // Implementar verificação de JWT aqui
  req.user = { id: 1, email: "mock@example.com" }; // Usuário mockado para testes
  next();
};

// Rotas para Fazendas
router.get("/", authenticateToken, async (req, res) => {
  try {
    const farms = await farmRepository.find({
      where: { ownerId: req.user!.id },
      relations: ["areas", "harvests"],
    });
    res.status(200).json(farms);
  } catch (error) {
    console.error("Erro ao listar fazendas:", error);
    res.status(500).json({ message: "Erro interno do servidor." });
  }
});

router.post("/", authenticateToken, async (req, res) => {
  try {
    const { name, location, total_area } = req.body;
    const farm = farmRepository.create({ name, location, total_area, ownerId: req.user!.id });
    await farmRepository.save(farm);
    res.status(201).json(farm);
  } catch (error) {
    console.error("Erro ao criar fazenda:", error);
    res.status(500).json({ message: "Erro interno do servidor." });
  }
});

// Rotas para Áreas
router.get("/:farmId/areas", authenticateToken, async (req, res) => {
  try {
    const { farmId } = req.params;
    const areas = await areaRepository.find({ where: { farmId: parseInt(farmId) } });
    res.status(200).json(areas);
  } catch (error) {
    console.error("Erro ao listar áreas:", error);
    res.status(500).json({ message: "Erro interno do servidor." });
  }
});

router.post("/:farmId/areas", authenticateToken, async (req, res) => {
  try {
    const { farmId } = req.params;
    const { name, size, coordinates, soilType } = req.body;

    const area = areaRepository.create({
      name,
      farmId: parseInt(farmId),
      size,
      coordinates: JSON.stringify(coordinates),
      soilType,
    });
    await areaRepository.save(area);

    // Atualizar total_area da fazenda
    const farm = await farmRepository.findOneBy({ id: parseInt(farmId) });
    if (farm) {
      farm.total_area = parseFloat(farm.total_area.toString()) + parseFloat(size.toString());
      await farmRepository.save(farm);
    }

    res.status(201).json(area);
  } catch (error) {
    console.error("Erro ao criar área:", error);
    res.status(500).json({ message: "Erro interno do servidor." });
  }
});

// Rotas para Safras
router.get("/:farmId/harvests", authenticateToken, async (req, res) => {
  try {
    const { farmId } = req.params;
    const harvests = await harvestRepository.find({ where: { farmId: parseInt(farmId) } });
    res.status(200).json(harvests);
  } catch (error) {
    console.error("Erro ao listar safras:", error);
    res.status(500).json({ message: "Erro interno do servidor." });
  }
});

router.post("/:farmId/harvests", authenticateToken, async (req, res) => {
  try {
    const { farmId } = req.params;
    const { name, cropType, season, startDate, endDate, status, areas } = req.body;

    const harvest = harvestRepository.create({
      name,
      farmId: parseInt(farmId),
      cropType,
      season,
      startDate,
      endDate,
      status,
    });
    await harvestRepository.save(harvest);

    if (areas && areas.length > 0) {
      for (const areaData of areas) {
        const harvestArea = harvestAreaRepository.create({
          harvestId: harvest.id,
          areaId: areaData.area_id,
          areaSize: areaData.area_size,
        });
        await harvestAreaRepository.save(harvestArea);
      }
    }

    res.status(201).json(harvest);
  } catch (error) {
    console.error("Erro ao criar safra:", error);
    res.status(500).json({ message: "Erro interno do servidor." });
  }
});

// Rotas para Atividades
router.get("/harvests/:harvestId/activities", authenticateToken, async (req, res) => {
  try {
    const { harvestId } = req.params;
    const activities = await activityRepository.find({ where: { harvestId: parseInt(harvestId) } });
    res.status(200).json(activities);
  } catch (error) {
    console.error("Erro ao listar atividades:", error);
    res.status(500).json({ message: "Erro interno do servidor." });
  }
});

router.post("/harvests/:harvestId/activities", authenticateToken, async (req, res) => {
  try {
    const { harvestId } = req.params;
    const { name, activityType, description, plannedDate, actualDate, status, cost } = req.body;

    const activity = activityRepository.create({
      harvestId: parseInt(harvestId),
      name,
      activityType,
      description,
      plannedDate,
      actualDate,
      status,
      cost,
    });
    await activityRepository.save(activity);

    res.status(201).json(activity);
  } catch (error) {
    console.error("Erro ao criar atividade:", error);
    res.status(500).json({ message: "Erro interno do servidor." });
  }
});

export default router;

