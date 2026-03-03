<template>
  <div class="stock-monitor-container">
    <h2>库存监控</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="耗材名称">
          <el-input v-model="searchForm.name" placeholder="请输入耗材名称"></el-input>
        </el-form-item>
        <el-form-item label="库存状态">
          <el-select v-model="searchForm.status" placeholder="请选择库存状态">
            <el-option label="正常" value="normal"></el-option>
            <el-option label="预警" value="warning"></el-option>
            <el-option label="不足" value="shortage"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="stockList" style="width: 100%">
        <el-table-column prop="id" label="耗材编号" width="120"></el-table-column>
        <el-table-column prop="name" label="耗材名称"></el-table-column>
        <el-table-column prop="category" label="分类" width="150"></el-table-column>
        <el-table-column prop="currentStock" label="当前库存" width="100"></el-table-column>
        <el-table-column prop="minStock" label="最小库存" width="100"></el-table-column>
        <el-table-column prop="status" label="库存状态" width="100">
          <template #default="scope">
            <el-tag :type="scope.row.status === 'normal' ? 'success' : scope.row.status === 'warning' ? 'warning' : 'danger'">
              {{ scope.row.status === 'normal' ? '正常' : scope.row.status === 'warning' ? '预警' : '不足' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="unit" label="单位" width="80"></el-table-column>
        <el-table-column label="操作" width="120" fixed="right">
          <template #default="scope">
            <el-button size="small" type="primary">详情</el-button>
          </template>
        </el-table-column>
      </el-table>
      <el-pagination
        v-model:current-page="currentPage"
        v-model:page-size="pageSize"
        :page-sizes="[10, 20, 50, 100]"
        layout="total, sizes, prev, pager, next, jumper"
        :total="total"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
        class="mt-4"
      ></el-pagination>
    </el-card>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'

const searchForm = reactive({
  name: '',
  status: ''
})

const stockList = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

const handleSearch = () => {
  // 模拟查询数据
  console.log('搜索条件:', searchForm)
}

const resetForm = () => {
  searchForm.name = ''
  searchForm.status = ''
}

const handleSizeChange = (size) => {
  pageSize.value = size
}

const handleCurrentChange = (current) => {
  currentPage.value = current
}

// 模拟数据
stockList.value = [
  {
    id: 'C001',
    name: '一次性活检钳',
    category: '活检器械',
    currentStock: 80,
    minStock: 50,
    status: 'normal',
    unit: '个'
  },
  {
    id: 'C002',
    name: '一次性注射针',
    category: '注射器械',
    currentStock: 45,
    minStock: 50,
    status: 'warning',
    unit: '个'
  },
  {
    id: 'C003',
    name: '一次性胃镜管',
    category: '内镜配件',
    currentStock: 10,
    minStock: 30,
    status: 'shortage',
    unit: '根'
  }
]

total.value = stockList.value.length
</script>

<style scoped>
.stock-monitor-container {
  padding: 20px;
}
</style>